// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.GameObject;
using UniRx;
using UniRx.Triggers;
using Germio.Core;

namespace Germio {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Maps physical gamepad inputs.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class InputMapper : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Indicates whether vibration is enabled for the controller.
        /// </summary>
        bool _use_vibration = true;

        /// <summary>
        /// Indicates whether the virtual controller is currently used.
        /// </summary>
        bool _use_virtual_controller;

        /// <summary>
        /// True after the one warning for a pad name with no usable pad was written (TASK-112).
        /// </summary>
        bool _pad_missing_noted;

        /// <summary>
        /// Says when the name of the pad has to be read (TASK-113).
        /// </summary>
        readonly PadNameWatch _pad_names = new();

        /// <summary>
        /// The pad of the frame before (TASK-113).
        /// </summary>
        Gamepad? _pad_last;

        /// <summary>
        /// The buttons worked out in code, when they are given (TASK-100).
        /// While a set is given, the 19 fields read it and not the devices.
        /// </summary>
        ButtonSet? _button_set;

        /// <summary>
        /// The controls of the devices, one for each of the 19 fields, made once,
        /// in the order of `ButtonSet.NAMES`. `mapGamepad()` changes which device
        /// control each one reads.
        /// </summary>
        readonly ControlButtonState[] _controls = makeControls();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Fields

        /// <summary>
        /// Holds the virtual controller GameObject instance.
        /// </summary>
        protected GameObject VirtualControllerObject;

        /// <summary>
        /// Holds the main gamepad button controls.
        /// </summary>
        protected IButtonState A_Button, B_Button, X_Button, Y_Button, Up_Button, Down_Button, Left_Button, Right_Button;

        /// <summary>
        /// Holds the shoulder and trigger button controls.
        /// </summary>
        protected IButtonState Left1_Button, Right1_Button, Left2_Button, Right2_Button;

        /// <summary>
        /// Holds the right stick button controls.
        /// </summary>
        protected IButtonState RightStick_Up_Button, RightStick_Down_Button, RightStick_Left_Button, RightStick_Right_Button, RightStick_Button;

        /// <summary>
        /// Holds the start and select button controls.
        /// </summary>
        protected IButtonState Start_Button, Select_Button;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected static Fields

        /// <summary>
        /// Indicates whether the look functionality is active.
        /// </summary>
        protected static bool Look = false;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Properties [noun, adjective]

        /// <summary>
        /// Gets or sets a value indicating whether a phone shakes when a button goes down.
        /// A game sets it to false while its own code presses the buttons, and not a finger.
        /// </summary>
        public static bool UsesVibration { get; set; } = true;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets a value indicating whether the virtual controller is currently used.
        /// </summary>
        public bool UseVirtualController { get => _use_virtual_controller; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The held value of the 19 buttons, as the body reads them now: bit n is
        /// the button at place n of `ButtonSet.NAMES`. For the trace of a play
        /// (TASK-110); it changes nothing.
        /// </summary>
        public int Held() {
            IButtonState?[] buttons = {
                A_Button, B_Button, X_Button, Y_Button, Up_Button, Down_Button, Left_Button, Right_Button,
                Left1_Button, Right1_Button, Left2_Button, Right2_Button,
                RightStick_Up_Button, RightStick_Down_Button, RightStick_Left_Button, RightStick_Right_Button, RightStick_Button,
                Start_Button, Select_Button
            };
            int held = 0;
            for (int i = 0; i < buttons.Length; i++) {
                if (buttons[i] is { isPressed: true }) {
                    held |= 1 << i;
                }
            }
            return held;
        }

        /// <summary>
        /// Points every one of the 19 fields at the given set, or back at the
        /// devices when the set is null. Whoever gives the set calls its Tick
        /// once a frame, before anything reads it; this class never does.
        /// See TASK-100 in TASKLIST.md.
        /// </summary>
        /// <param name="set">The buttons to read, or null to read the devices.</param>
        public void UseButtonSet(ButtonSet? set) {
            _button_set = set;
            if (set is null) {
                useControls();
                return;
            }
            A_Button = set.Of(index: 0); // a
            B_Button = set.Of(index: 1); // b
            X_Button = set.Of(index: 2); // x
            Y_Button = set.Of(index: 3); // y
            Up_Button = set.Of(index: 4); // up
            Down_Button = set.Of(index: 5); // down
            Left_Button = set.Of(index: 6); // left
            Right_Button = set.Of(index: 7); // right
            Left1_Button = set.Of(index: 8); // left1
            Right1_Button = set.Of(index: 9); // right1
            Left2_Button = set.Of(index: 10); // left2
            Right2_Button = set.Of(index: 11); // right2
            RightStick_Up_Button = set.Of(index: 12); // right_stick_up
            RightStick_Down_Button = set.Of(index: 13); // right_stick_down
            RightStick_Left_Button = set.Of(index: 14); // right_stick_left
            RightStick_Right_Button = set.Of(index: 15); // right_stick_right
            RightStick_Button = set.Of(index: 16); // right_stick
            Start_Button = set.Of(index: 17); // start
            Select_Button = set.Of(index: 18); // select
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Start is called before the first frame update.
        protected void Start() {
            /// <summary>
            /// Called by Unity before the first frame update. Initializes the virtual controller and sets up input subscriptions.
            /// </summary>
            // Gets virtual controller.
            VirtualControllerObject = Find(name: "VController");
            // A finger from the scene before does not press the buttons of this one (TASK-119).
            if (VirtualControllerObject) {
                ButtonWait.PutOn(buttons: VirtualControllerObject);
            }

            // Points the 19 fields at the controls of the devices (TASK-100).
            if (_button_set is null) {
                useControls();
            }

            // Update is called once per frame.
            this.UpdateAsObservable()
                .Subscribe(onNext: _ => {
                    mapGamepad();
                }).AddTo(gameObjectComponent: this);

            #region mobile phone vibration.

            // Gets vibration on button press.
            this.UpdateAsObservable()
                .Where(predicate: _ =>
                    _button_set is null && VirtualControllerObject && _use_vibration && UsesVibration &&
                    (A_Button.wasPressedThisFrame || B_Button.wasPressedThisFrame || X_Button.wasPressedThisFrame || Y_Button.wasPressedThisFrame ||
                    Up_Button.wasPressedThisFrame || Down_Button.wasPressedThisFrame || Left_Button.wasPressedThisFrame || Right_Button.wasPressedThisFrame ||
                    Left1_Button.wasPressedThisFrame || Right1_Button.wasPressedThisFrame || 
                    Select_Button.wasPressedThisFrame || Start_Button.wasPressedThisFrame))
                .Subscribe(onNext: _ => {
                    AndroidVibrator.Vibrate(milliseconds: 50L);
                }).AddTo(gameObjectComponent: this);

            // Disables vibration if start + X are pressed together.
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    (X_Button.isPressed && Start_Button.wasPressedThisFrame) || 
                    (X_Button.wasPressedThisFrame && Start_Button.isPressed))
                .Subscribe(onNext: _ => {
                    _use_vibration = !_use_vibration;
                }).AddTo(gameObjectComponent: this);

            #endregion
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Makes the controls of the devices, one for each of the 19 fields, once.
        /// </summary>
        static ControlButtonState[] makeControls() {
            var controls = new ControlButtonState[ButtonSet.COUNT];
            for (int i = 0; i < controls.Length; i++) {
                controls[i] = new ControlButtonState();
            }
            return controls;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Points the 19 fields at the controls of the devices (TASK-100).
        /// </summary>
        void useControls() {
            A_Button = _controls[0]; // a
            B_Button = _controls[1]; // b
            X_Button = _controls[2]; // x
            Y_Button = _controls[3]; // y
            Up_Button = _controls[4]; // up
            Down_Button = _controls[5]; // down
            Left_Button = _controls[6]; // left
            Right_Button = _controls[7]; // right
            Left1_Button = _controls[8]; // left1
            Right1_Button = _controls[9]; // right1
            Left2_Button = _controls[10]; // left2
            Right2_Button = _controls[11]; // right2
            RightStick_Up_Button = _controls[12]; // right_stick_up
            RightStick_Down_Button = _controls[13]; // right_stick_down
            RightStick_Left_Button = _controls[14]; // right_stick_left
            RightStick_Right_Button = _controls[15]; // right_stick_right
            RightStick_Button = _controls[16]; // right_stick
            Start_Button = _controls[17]; // start
            Select_Button = _controls[18]; // select
        }

        /// <summary>
        /// Maps physical and virtual gamepad inputs to button fields and sets up controller state.
        /// </summary>
        void mapGamepad() {
            // While a set is given, the devices are not read (TASK-100).
            if (_button_set is not null) {
                return;
            }
            // Checks if a physical gamepad is connected, and picks what is read (TASK-112).
            Gamepad? pad = Gamepad.current;
            // The last one that was used may be gone, while another one is there (TASK-117).
            for (int i = 0; i < Gamepad.all.Count && (pad is null || !pad.added); i++) {
                pad = Gamepad.all[i];
            }
            bool pad_present = pad is not null && pad.added && pad.dpad is not null && pad.rightStick is not null;
            // A read of the names makes an array, so it is done only when there is news (TASK-113).
            if (_pad_names.Asks(present: pad_present, changed: !ReferenceEquals(pad, _pad_last))) {
                string[] controller_names = Input.GetJoystickNames();
                _pad_names.Take(named: PadPick.HasName(names: controller_names));
            }
            _pad_last = pad;
            bool pad_named = _pad_names.Named;
            PadSource source = PadPick.Of(
                pad_named: pad_named,
                pad_present: pad_present,
                on_windows: Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor
            );
            // A name is given but no usable pad: the facts are written one time only.
            if (pad_named && !pad_present && !_pad_missing_noted) {
                _pad_missing_noted = true;
                Debug.LogWarning($"InputMapper: a pad name is given but the pad is not usable (the device is null: {pad is null}, not added: {pad is not null && !pad.added}, dpad is null: {pad?.dpad is null}, rightStick is null: {pad?.rightStick is null})");
            }
            // Uses PC keyboard if no gamepad is connected.
            if (source == PadSource.Keys) {
                VirtualControllerObject.SetActive(value: false);
                _use_virtual_controller = false;
                _controls[4].Point(control: Keyboard.current.upArrowKey); // up
                _controls[5].Point(control: Keyboard.current.downArrowKey); // down
                _controls[6].Point(control: Keyboard.current.leftArrowKey); // left
                _controls[7].Point(control: Keyboard.current.rightArrowKey); // right
                _controls[3].Point(control: Keyboard.current.aKey); // y
                _controls[1].Point(control: Keyboard.current.zKey); // b
                _controls[2].Point(control: Keyboard.current.sKey); // x
                _controls[0].Point(control: Keyboard.current.xKey); // a
                _controls[18].Point(control: Keyboard.current.cKey); // select
                _controls[17].Point(control: Keyboard.current.vKey); // start
                _controls[8].Point(control: Keyboard.current.qKey); // left1 
                _controls[10].Point(control: Keyboard.current.wKey); // left2
                _controls[9].Point(control: Keyboard.current.eKey); // right1  
                _controls[11].Point(control: Keyboard.current.rKey); // right2
                _controls[12].Point(control: Keyboard.current.pageUpKey); // right_stick_up
                _controls[13].Point(control: Keyboard.current.pageDownKey); // right_stick_down
                _controls[14].Point(control: Keyboard.current.homeKey); // right_stick_left
                _controls[15].Point(control: Keyboard.current.endKey); // right_stick_right
                _controls[16].Point(control: Keyboard.current.insertKey); // right_stick
                return;
            }
            bool use_virtual = source == PadSource.VirtualOnly || source == PadSource.VirtualAndPad;
            VirtualControllerObject.SetActive(value: use_virtual);
            _use_virtual_controller = use_virtual;
            // No gamepad device is there: nothing more is read (it fell here before).
            if (source == PadSource.VirtualOnly) {
                return;
            }
            // It cannot come here with no pad; this is for the compiler.
            if (pad is null) {
                return;
            }
            // Identifies the OS and sets button mappings accordingly.
            _controls[4].Point(control: pad.dpad.up); // up
            _controls[5].Point(control: pad.dpad.down); // down
            _controls[6].Point(control: pad.dpad.left); // left
            _controls[7].Point(control: pad.dpad.right); // right
            _controls[17].Point(control: pad.startButton); // start
            _controls[18].Point(control: pad.selectButton); // select
            if (Application.platform == RuntimePlatform.Android) {
                // For Android OS.
                _controls[0].Point(control: pad.aButton); // a
                _controls[1].Point(control: pad.bButton); // b
                _controls[2].Point(control: pad.xButton); // x
                _controls[3].Point(control: pad.yButton); // y
            } else if (Application.platform == RuntimePlatform.WindowsPlayer) {
                // For Windows OS.
                _controls[0].Point(control: pad.bButton); // a
                _controls[1].Point(control: pad.aButton); // b
                _controls[2].Point(control: pad.yButton); // x
                _controls[3].Point(control: pad.xButton); // y
            } else {
                // For other platforms (e.g., during Unity development).
                // FIXME: Can't get correct mapping during Unity development.
                _controls[0].Point(control: pad.bButton); // a
                _controls[1].Point(control: pad.aButton); // b
                _controls[2].Point(control: pad.yButton); // x
                _controls[3].Point(control: pad.xButton); // y
            }
            // Sets shoulder and trigger buttons for gamepad.
            _controls[8].Point(control: pad.leftShoulder); // left1
            _controls[9].Point(control: pad.rightShoulder); // right1
            _controls[10].Point(control: pad.leftTrigger); // left2
            _controls[11].Point(control: pad.rightTrigger); // right2
            // Sets right stick direction buttons.
            _controls[12].Point(control: pad.rightStick.up); // right_stick_up
            _controls[13].Point(control: pad.rightStick.down); // right_stick_down
            _controls[14].Point(control: pad.rightStick.left); // right_stick_left
            _controls[15].Point(control: pad.rightStick.right); // right_stick_right
            _controls[16].Point(control: pad.rightStickButton); // right_stick
        }
    }
}