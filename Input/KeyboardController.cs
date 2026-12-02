using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using TeamUno.Mario.Commands;
using TeamUno.Mario.Interfaces;

namespace TeamUno.Mario.Input
{
    internal class KeyboardController : IController
    {
        private enum CommandType
        {
            MoveLeft,
            MoveRight,
            StopMoving,
            Crouch,
            Stand,
            Jump,
            ClimbUp,
            ClimbDown,
            StopClimbing,
            Quit,
            Reset,
            Pause,
            Mute,
            EnterPipe,
            ThrowFireball
        }

        private KeyboardState _previousKeyState;
        private bool _isJumpHeld;
        private bool _isSprintHeld;
        private readonly Dictionary<Keys, ICommand> _heldCommands;
        private readonly Dictionary<Keys, ICommand> _pressedCommands;
        private readonly List<ICommand> _pendingCommands = new List<ICommand>();
        private readonly IGameActions _gameActions;
        private readonly KeyBindings _bindings;
        private readonly Dictionary<CommandType, ICommand> _commands;
        private readonly IReadOnlyList<LoadAreaCommand> _areaCommands;

        public bool IsJumpHeld
        {
            get
            {
                return _isJumpHeld;
            }
        }

        public bool IsSprintHeld
        {
            get
            {
                return _isSprintHeld;
            }
        }

        public KeyboardController(IPlayer player, IGameActions gameActions, KeyBindings bindings)
        {
            ArgumentNullException.ThrowIfNull(player);
            ArgumentNullException.ThrowIfNull(gameActions);
            ArgumentNullException.ThrowIfNull(bindings);

            _gameActions = gameActions;
            _bindings = bindings;

            _commands = new Dictionary<CommandType, ICommand>
            {
                { CommandType.MoveLeft, new MoveCommand(player, -1) },
                { CommandType.MoveRight, new MoveCommand(player, 1) },
                { CommandType.StopMoving, new MoveCommand(player, 0) },
                { CommandType.Crouch, new CrouchCommand(player, true) },
                { CommandType.Stand, new CrouchCommand(player, false) },
                { CommandType.Jump, new JumpCommand(player) },
                { CommandType.ClimbUp, new ClimbCommand(player, -1) },
                { CommandType.ClimbDown, new ClimbCommand(player, 1) },
                { CommandType.StopClimbing, new ClimbCommand(player, 0) },
                { CommandType.Quit, new QuitCommand(gameActions) },
                { CommandType.Reset, new ResetCommand(gameActions) },
                { CommandType.Pause, new PauseCommand(gameActions) },
                { CommandType.Mute, new MuteCommand(gameActions) },
                { CommandType.EnterPipe, new EnterPipeCommand(player) },
                { CommandType.ThrowFireball, new ThrowFireballCommand(player) }
            };

            _areaCommands = new List<LoadAreaCommand>
            {
                new LoadAreaCommand(gameActions, "overworld"),
                new LoadAreaCommand(gameActions, "underground"),
                new LoadAreaCommand(gameActions, "test"),
                new LoadAreaCommand(gameActions, "test", "items"),
                new LoadAreaCommand(gameActions, "test", "combat"),
                new LoadAreaCommand(gameActions, "test", "bowser"),
                new LoadAreaCommand(gameActions, "test", "pipes"),
                new LoadAreaCommand(gameActions, "bowser-party"),
                new LoadAreaCommand(gameActions, "test", "ledge")
            };

            _heldCommands = new Dictionary<Keys, ICommand>();
            _pressedCommands = new Dictionary<Keys, ICommand>();

            // must come after all the commands above exist
            BuildMaps();
            _bindings.Changed += BuildMaps;
        }

        public void Update()
        {
            Update(Keyboard.GetState());
        }

        public void Update(KeyboardState keyboardState)
        {
            ReadBindings(keyboardState);
            _isSprintHeld = keyboardState.IsKeyDown(_bindings.Get(GameAction.Sprint));
            _previousKeyState = keyboardState;
            ExecuteCommands();
        }

        // call after the menu closes so keys held in the menu don't count as new presses
        public void ResetInput()
        {
            _previousKeyState = Keyboard.GetState();
            _isJumpHeld = false;
            _isSprintHeld = false;
        }

        private void BuildMaps()
        {
            _heldCommands.Clear();
            _heldCommands[_bindings.Get(GameAction.MoveLeft)] = GetCommand(CommandType.MoveLeft);
            _heldCommands[Keys.Left] = GetCommand(CommandType.MoveLeft);
            _heldCommands[_bindings.Get(GameAction.MoveRight)] = GetCommand(CommandType.MoveRight);
            _heldCommands[Keys.Right] = GetCommand(CommandType.MoveRight);
            _heldCommands[_bindings.Get(GameAction.Crouch)] = GetCommand(CommandType.Crouch);
            _heldCommands[Keys.Down] = GetCommand(CommandType.Crouch);

            _pressedCommands.Clear();
            _pressedCommands[Keys.Q] = GetCommand(CommandType.Quit);   // Escape now opens the menu
            _pressedCommands[_bindings.Get(GameAction.Restart)] = GetCommand(CommandType.Reset);
            _pressedCommands[_bindings.Get(GameAction.Pause)] = GetCommand(CommandType.Pause);
            _pressedCommands[_bindings.Get(GameAction.Mute)] = GetCommand(CommandType.Mute);
            _pressedCommands[Keys.Down] = GetCommand(CommandType.EnterPipe);
            _pressedCommands[_bindings.Get(GameAction.Crouch)] = GetCommand(CommandType.EnterPipe);
            _pressedCommands[_bindings.Get(GameAction.Jump)] = GetCommand(CommandType.Jump);
            _pressedCommands[Keys.Up] = GetCommand(CommandType.Jump);
            _pressedCommands[Keys.Space] = GetCommand(CommandType.Jump);
            _pressedCommands[_bindings.Get(GameAction.Fireball)] = GetCommand(CommandType.ThrowFireball);
            _pressedCommands[Keys.N] = GetCommand(CommandType.ThrowFireball);

            Keys[] areaKeys = { Keys.F1, Keys.F2, Keys.F3, Keys.F4, Keys.F5, Keys.F6, Keys.F7, Keys.F8, Keys.F9 };
            for (int index = 0; index < areaKeys.Length; index = index + 1)
            {
                _pressedCommands[areaKeys[index]] = _areaCommands[index];
            }
        }

        private void ReadBindings(KeyboardState keyboardState)
        {
            _pendingCommands.Clear();
            _isJumpHeld = false;

            foreach (Keys key in keyboardState.GetPressedKeys())
            {
                QueueHeldCommand(key);
                QueuePressedCommand(key);
                QueueClimbCommand(key);
            }

            AddStopCommandIfNeeded(CommandType.ClimbUp, CommandType.ClimbDown, CommandType.StopClimbing);
            AddStopCommandIfNeeded(CommandType.MoveLeft, CommandType.MoveRight, CommandType.StopMoving);
        }

        private void QueueHeldCommand(Keys key)
        {
            if (_heldCommands.TryGetValue(key, out ICommand command))
            {
                _pendingCommands.Add(command);
            }
        }

        private void QueuePressedCommand(Keys key)
        {
            if (!_pressedCommands.TryGetValue(key, out ICommand command))
            {
                return;
            }

            if (command == GetCommand(CommandType.Jump))
            {
                _isJumpHeld = true;
            }

            if (_previousKeyState.IsKeyUp(key))
            {
                _pendingCommands.Add(command);
            }
        }

        private void QueueClimbCommand(Keys key)
        {
            if (key == _bindings.Get(GameAction.Jump) || key == Keys.Up)
            {
                _pendingCommands.Add(GetCommand(CommandType.ClimbUp));
            }
            else if (key == _bindings.Get(GameAction.Crouch) || key == Keys.Down)
            {
                _pendingCommands.Add(GetCommand(CommandType.ClimbDown));
            }
        }

        private void AddStopCommandIfNeeded(CommandType firstDirection, CommandType secondDirection, CommandType stop)
        {
            ICommand firstCommand = GetCommand(firstDirection);
            ICommand secondCommand = GetCommand(secondDirection);
            bool hasFirstDirection = _pendingCommands.Contains(firstCommand);
            bool hasSecondDirection = _pendingCommands.Contains(secondCommand);

            if ((!hasFirstDirection && !hasSecondDirection) || (hasFirstDirection && hasSecondDirection))
            {
                _pendingCommands.Add(GetCommand(stop));
            }
        }

        private void ExecuteCommands()
        {
            if (_pendingCommands.Contains(GetCommand(CommandType.Quit)))
            {
                GetCommand(CommandType.Quit).Execute();
                return;
            }

            if (_pendingCommands.Contains(GetCommand(CommandType.Reset)))
            {
                GetCommand(CommandType.Reset).Execute();
                return;
            }

            foreach (ICommand command in _pendingCommands)
            {
                if (command is LoadAreaCommand)
                {
                    command.Execute();
                    return;
                }
            }

            if (_pendingCommands.Contains(GetCommand(CommandType.Pause)))
            {
                GetCommand(CommandType.Pause).Execute();
                return;
            }

            if (!_gameActions.CanControlPlayer)
            {
                return;
            }

            if (!_pendingCommands.Contains(GetCommand(CommandType.Crouch)))
            {
                GetCommand(CommandType.Stand).Execute();
            }

            bool opposingMovement = _pendingCommands.Contains(GetCommand(CommandType.MoveLeft))
                && _pendingCommands.Contains(GetCommand(CommandType.MoveRight));

            foreach (ICommand command in _pendingCommands)
            {
                if (opposingMovement && (command == GetCommand(CommandType.MoveLeft) || command == GetCommand(CommandType.MoveRight)))
                {
                    continue;
                }

                if (_pendingCommands.Contains(GetCommand(CommandType.ClimbUp))
                    && _pendingCommands.Contains(GetCommand(CommandType.ClimbDown))
                    && (command == GetCommand(CommandType.ClimbUp) || command == GetCommand(CommandType.ClimbDown)))
                {
                    continue;
                }

                command.Execute();
            }
        }

        private ICommand GetCommand(CommandType commandType)
        {
            return _commands[commandType];
        }
    }
}