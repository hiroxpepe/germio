// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using static System.Math;
using UnityEngine;
using UnityEngine.Serialization;
using static UnityEngine.GameObject;
using static UnityEngine.Vector3;
using UniRx;
using UniRx.Triggers;
using Germio;
using Germio.Core;
using Germio.Systems;
using static Germio.Env;
using static Germio.Utils;

namespace Germio.Players {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Controls the Human player, including movement and interactions.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public partial class Human : InputMapper {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Says if the body is on the ground (TASK-115).
        /// </summary>
        readonly FootState _foot = new();

        /// <summary>
        /// The walls that the body is at.
        /// </summary>
        readonly WallPush _walls = new();

        /// <summary>
        /// The stops of a jump that wait for their time (TASK-113).
        /// </summary>
        readonly DelayLine _stops = new(seconds: 0.05f, size: 32);

        /// <summary>
        /// The contacts of one touch, in an array made once.
        /// </summary>
        readonly ContactPoint[] _contacts = new ContactPoint[8];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Fields

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // References [bool => is+adjective, has+past participle, can+verb prototype, triad verb]

        /// <summary>
        /// Gets the jump power of the player.
        /// </summary>
        [SerializeField] protected float _JUMP_POWER = 10.0f;

        /// <summary>
        /// Gets the rotational speed of the player.
        /// </summary>
        [SerializeField] protected float _ROTATIONAL_SPEED = 10.0f;

        /// <summary>
        /// Gets the forward speed limit of the player.
        /// </summary>
        [SerializeField] protected float _FORWARD_SPEED_LIMIT = 1.5f;

        /// <summary>
        /// Gets the running speed limit of the player.
        /// </summary>
        [SerializeField] protected float _RUN_SPEED_LIMIT = 3.25f;

        /// <summary>
        /// Gets the backward speed limit of the player.
        /// </summary>
        [SerializeField] protected float _BACKWARD_SPEED_LIMIT = 1.0f;

        /// <summary>
        /// Gets the animation component for the player.
        /// </summary>
        [FormerlySerializedAs("_simple_anime")]
        [SerializeField] protected SimpleAnimation SimpleAnime;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Fields

        /// <summary>
        /// Handles update logic for the player.
        /// </summary>
        protected Human_DoUpdate DoUpdate;

        /// <summary>
        /// Handles fixed update logic for the player.
        /// </summary>
        protected Human_DoFixedUpdate DoFixedUpdate;

        /// <summary>
        /// Handles acceleration logic for the player.
        /// </summary>
        protected Human_Acceleration Acceleration;

        /// <summary>
        /// Stores the player's positions from previous frames.
        /// </summary>
        protected Vector3[] PreviousPosition = new Vector3[60];

        /// <summary>
        /// Gets the reference to the game system.
        /// </summary>
        protected GameSystem GameSystem;

        /// <summary>
        /// Gets the reference to the sound system.
        /// </summary>
        protected SoundSystem SoundSystem;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Events [verb, verb phrase]

        /// <summary>
        /// Occurs when the player is grounded.
        /// </summary>
        public event Action? OnGrounded;

        /// <summary>
        /// Occurs when the player state is updated.
        /// </summary>
        public event Changed? Updated;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets or sets the transform position of the player.
        /// </summary>
        public Vector3 Position { 
            get => transform.position; 
            set { 
                transform.position = value; 
                Updated?.Invoke(sender: this, e: new(nameof(Position)));
            }
        }

        /// <summary>
        /// Gets or sets the transform rotation of the player.
        /// </summary>
        public Quaternion Rotation { 
            get => transform.rotation; 
            set { 
                transform.rotation = value; 
                Updated?.Invoke(sender: this, e: new(nameof(Rotation)));
            }
        }

        /// <summary>
        /// Gets a value indicating whether the player is facing a surface.
        /// </summary>
        public bool Facing { get => DoUpdate.Facing; }

        /// <summary>
        /// The four states of the body, for the trace of a play (TASK-110), read only.
        /// </summary>
        public (bool Grounded, bool Climbing, bool Pushing, bool Facing) TraceState { get => (DoUpdate.Grounded, DoUpdate.Climbing, DoUpdate.Pushing, DoUpdate.Facing); }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Properties [noun, adjective]

        /// <summary>
        /// Gets how fast the body turns now, in degrees in a second. More than 0 is to the right.
        /// </summary>
        protected float Turn { get; private set; }

        /// <summary>
        /// Gets how long a turn on the ground takes from rest to its most, in seconds. With 0 it is at once.
        /// </summary>
        protected virtual float TurnStart { get => 0f; }

        /// <summary>
        /// Gets how long a turn on the ground takes to come to rest, in seconds. With 0 it is at once.
        /// </summary>
        protected virtual float TurnEnd { get => 0f; }

        /// <summary>
        /// Gets a value indicating whether the update process should continue.
        /// </summary>
        protected bool ContinueUpdate {
            get {
                return !Look && !DoUpdate.Pushing;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // protected Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods handler.

        /// <summary>
        /// Handles ability initialization for the player. Override to add custom ability setup.
        /// </summary>
        protected virtual void abilities_OnAwake() { }

        /// <summary>
        /// Handles update method initialization for the player. Override to add custom update setup.
        /// </summary>
        protected virtual void abilities_OnStart() { }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // Awake is called when the script instance is being loaded.
        void Awake() {
            DoUpdate = Human_DoUpdate.GetInstance();
            DoFixedUpdate = Human_DoFixedUpdate.GetInstance();
            Acceleration = Human_Acceleration.GetInstance(parent: this);
            GameSystem = Find(name: GAME_SYSTEM).Get<GameSystem>();
            SoundSystem = Find(name: SOUND_SYSTEM).Get<SoundSystem>();

            /// <summary>
            /// Sets load Methods handler.
            /// </summary>
            abilities_OnAwake();
        }

        /// <summary>
        /// Called before the first frame update.
        /// </summary>
        new void Start() {
            base.Start();

            const float ADD_FORCE_VALUE = 12.0f;

            /// <remarks>
            /// Rigidbody should be only used in FixedUpdate.
            /// </remarks>
            Rigidbody rb = transform.Get<Rigidbody>();

            /// <remarks>
            /// Must come before every other stream of FixedUpdate: it ends the touches of the step before.
            /// </remarks>
            this.FixedUpdateAsObservable()
                .Subscribe(onNext: _ => {
                    _foot.Step(seconds: Time.fixedDeltaTime, sleeping: rb.IsSleeping());
                    _walls.Step(sleeping: rb.IsSleeping());
                    _walls.Flies = !_foot.Grounded;
                    holdAtWall(rb: rb);
                    giveGround();
                }).AddTo(gameObjectComponent: this);

            // FIXME: to integrate with Energy function.
            this.FixedUpdateAsObservable()
                .Subscribe(onNext: _ => {
                    Acceleration.PreviousSpeed = Acceleration.CurrentSpeed;// hold previous speed.
                    Acceleration.CurrentSpeed = rb.linearVelocity.magnitude; // get speed.
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Idle
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    !Up_Button.isPressed && !Down_Button.isPressed &&
                    DoUpdate.Ready)
                .Subscribe(onNext: _ => {
                    SimpleAnime.Play(stateName: "Default");
                    SoundSystem.StopSfxClip();
                    DoFixedUpdate.Apply(type: FixedUpdate.Idle);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    !DoUpdate.Climbing && DoFixedUpdate.Idle)
                .Subscribe(onNext: _ => {
                    rb.useGravity = true;
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Walk
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    Up_Button.isPressed && !Y_Button.isPressed && !DoUpdate.VirtualControllerMode &&
                    DoUpdate.Ready)
                .Subscribe(onNext: _ => {
                    if (DoUpdate.Grounded) { 
                        SimpleAnime.Play(stateName: "Walk");
                        SoundSystem.Play(type: SfxClip.Walk) ;
                    }
                    DoFixedUpdate.Apply(type: FixedUpdate.Walk);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    DoFixedUpdate.Walk && Acceleration.CanWalk)
                .Subscribe(onNext: _ => {
                    const float ADJUST_VALUE = 7.5f;
                    rb.AddForce(force: open(way: transform.forward, speed: rb.linearVelocity, most: _FORWARD_SPEED_LIMIT) * ADD_FORCE_VALUE * ADJUST_VALUE, mode: ForceMode.Acceleration);
                    DoFixedUpdate.Cancel(type: FixedUpdate.Walk);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Run
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    Up_Button.isPressed && (Y_Button.isPressed || DoUpdate.VirtualControllerMode) &&
                    DoUpdate.ReadyForAnyGround)
                .Subscribe(onNext: _ => {
                    if (DoUpdate.Grounded && !DoUpdate.Climbing) { 
                        SimpleAnime.Play(stateName: "Run");
                        SoundSystem.Play(type: SfxClip.Run);
                    }
                    DoFixedUpdate.Apply(type: FixedUpdate.Run);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    DoFixedUpdate.Run && Acceleration.CanRun)
                .Subscribe(onNext: _ => {
                    const float ADJUST_VALUE = 7.5f;
                    rb.AddForce(force: open(way: transform.forward, speed: rb.linearVelocity, most: _RUN_SPEED_LIMIT) * ADD_FORCE_VALUE * ADJUST_VALUE, mode: ForceMode.Acceleration);
                    DoFixedUpdate.Cancel(type: FixedUpdate.Run);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Backward
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ =>  
                    Down_Button.isPressed &&
                    DoUpdate.Ready)
                .Subscribe(onNext: _ => {
                    SimpleAnime.Play(stateName: "Walk");
                    SoundSystem.Play(type: SfxClip.Walk);
                    DoFixedUpdate.Apply(type: FixedUpdate.Backward);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    DoFixedUpdate.Backward && Acceleration.CanBackward)
                .Subscribe(onNext: _ => {
                    const float ADJUST_VALUE = 7.5f;
                    rb.AddForce(force: open(way: -transform.forward, speed: rb.linearVelocity, most: _BACKWARD_SPEED_LIMIT) * ADD_FORCE_VALUE * ADJUST_VALUE, mode: ForceMode.Acceleration);
                    DoFixedUpdate.Cancel(type: FixedUpdate.Backward);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Stop TODO: stop anime fbx.
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    (Up_Button.wasReleasedThisFrame || Down_Button.wasReleasedThisFrame) &&
                    DoUpdate.Ready)
                .Subscribe(onNext: _ => {
                    //SimpleAnime.Play("Stop");
                    DoFixedUpdate.Apply(type: FixedUpdate.Stop);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    DoFixedUpdate.Stop)
                .Subscribe(onNext: _ => {
                    rb.linearVelocity = new(x: 0f, y: 0f, z: 0f);
                    DoFixedUpdate.Cancel(type: FixedUpdate.Stop);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// On virtual controller mode.
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    Y_Button.wasReleasedThisFrame && UseVirtualController)
                .Subscribe(onNext: _ => {
                    DoUpdate.VirtualControllerMode = true;
                    Observable.TimerFrame(dueTimeFrameCount: 45)
                        .Subscribe(onNext: _ => {
                            DoUpdate.VirtualControllerMode = false;
                        }).AddTo(this);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Jump
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    B_Button.wasPressedThisFrame &&
                    DoUpdate.Ready)
                .Subscribe(onNext: _ => {
                    _foot.Leap();
                    giveGround();
                    SimpleAnime.Play(stateName: "Jump");
                    SoundSystem.Play(type: SfxClip.Jump);
                    DoFixedUpdate.Apply(type: FixedUpdate.Jump);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    DoFixedUpdate.Jump)
                .Subscribe(onNext: _ => {
                    const float ADJUST_VALUE = 2.0f;
                    rb.useGravity = true;
                    rb.AddRelativeForce(force: up * Acceleration.JumpPower * ADD_FORCE_VALUE * ADJUST_VALUE, mode: ForceMode.Acceleration);
                    DoFixedUpdate.Cancel(type: FixedUpdate.Jump);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Abort jump.
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    B_Button.wasReleasedThisFrame &&
                    !DoUpdate.Grounded &&
                    ContinueUpdate)
                .Subscribe(onNext: _ => {
                    DoFixedUpdate.Apply(type: FixedUpdate.AbortJump);
                }).AddTo(gameObjectComponent: this);

            this.FixedUpdateAsObservable()
                .Where(predicate: _ => 
                    !DoUpdate.Climbing && DoFixedUpdate.AbortJump)
                .Subscribe(onNext: _ => {
                    _stops.Begin(now: Time.time);
                }).AddTo(gameObjectComponent: this);

            // It comes after all Update functions and before the position of the frame is kept, as the timer did.
            this.LateUpdateAsObservable()
                .Subscribe(onNext: _ => {
                    while (_stops.TryEnd(now: Time.time)) {
                        if (!isDown()) {
                            rb.useGravity = true;
                            Vector3 velocity = rb.linearVelocity;
                            rb.linearVelocity = new(x: velocity.x, y: 0, z: velocity.z);
                        }
                        DoFixedUpdate.Cancel(type: FixedUpdate.AbortJump);
                    }
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Rotate(yaw).
            /// </summary>
            this.UpdateAsObservable()
                .Subscribe(onNext: _ => {
                    if (!DoUpdate.ReadyForAnyGround) {
                        Turn = 0f;
                        return;
                    }
                    int axis = Right_Button.isPressed ? 1 : Left_Button.isPressed ? -1 : 0;
                    float top = _ROTATIONAL_SPEED * ADD_FORCE_VALUE;
                    // In the air it is at once, so that a landing can be put right.
                    Turn = TurnStep.Go(
                        now: Turn,
                        to: axis * top,
                        top: top,
                        start: DoUpdate.Grounded ? TurnStart : 0f,
                        end: DoUpdate.Grounded ? TurnEnd : 0f,
                        seconds: Time.deltaTime
                    );
                    transform.Rotate(
                        xAngle: 0, 
                        yAngle: Turn * Time.deltaTime, 
                        zAngle: 0
                    );
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Freeze anime.
            /// </summary>
            this.UpdateAsObservable()
                .Where(predicate: _ => 
                    GameSystem.HasEnded)
                .Subscribe(onNext: _ => {
                    SimpleAnime.enabled = false;
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// When touching grounds and blocks. The names were read before play (TASK-113).
            /// </summary>
            PieceBook.ReadAll();
            this.OnCollisionEnterAsObservable()
                .Where(predicate: x => 
                    PieceBook.IsFloor(one: x.gameObject))
                .Subscribe(onNext: x => {
                    takeTouch(touch: x, rb: rb);
                }).AddTo(gameObjectComponent: this);

            this.OnCollisionStayAsObservable()
                .Where(predicate: x => 
                    PieceBook.IsFloor(one: x.gameObject))
                .Subscribe(onNext: x => {
                    takeTouch(touch: x, rb: rb);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// When touching a wall of any name. What moves by itself is no wall.
            /// </summary>
            this.OnCollisionEnterAsObservable()
                .Subscribe(onNext: x => {
                    takeWall(touch: x);
                }).AddTo(gameObjectComponent: this);

            this.OnCollisionStayAsObservable()
                .Subscribe(onNext: x => {
                    takeWall(touch: x);
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// When leaving blocks.
            /// TODO: to Block ?
            /// </summary>
            this.OnCollisionExitAsObservable()
                .Where(predicate: x => 
                    !DoUpdate.Climbing &&
                    (PieceBook.Of(one: x.gameObject) & PieceKind.Block) != 0)
                .Subscribe(onNext: x => {
                    rb.useGravity = true;
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Freeze
            /// </summary>
            this.OnCollisionStayAsObservable()
                .Where(predicate: x => 
                    (Up_Button.isPressed || Down_Button.isPressed) && 
                    !DoUpdate.Climbing && !DoUpdate.Facing && !DoUpdate.Pushing && Acceleration.Freeze &&
                    PieceBook.IsFloor(one: x.gameObject) && 
                    gameObject.IsHitSide(target: x.gameObject))
                .Subscribe(onNext: x => {
                    double reach = gameObject.GetReach(target: x.gameObject); // FIXME: Case the block size is other than 1.
                    // Moves left or right.
                    if (DoUpdate.Grounded && (reach < 0.5d || reach >= 0.99d)) {
                        // At a wall the body stays where it is (TASK-121).
                        if (!_walls.On) {
                            gameObject.MoveLeftOrRight(direction: GetDirection(forward_vector: transform.forward));
                        }
                        rb.useGravity = true;
                    }
                    // Forcibly moves up.
                    else if (reach >= 0.5d && reach < 0.99d) {
                        rb.useGravity = false;
                        gameObject.MoveUp();
                        rb.useGravity = true;
                    }
                    // Forcibly moves down.
                    else {
                        // At a wall in the air the body falls by itself (TASK-121).
                        if (!_walls.On) {
                            gameObject.MoveDown();
                        }
                        rb.useGravity = true;
                    }
                }).AddTo(gameObjectComponent: this);

            /// <summary>
            /// Sets update methods handler.
            /// </summary>
            abilities_OnStart();

            // LateUpdate is called after all Update functions have been called.
            this.LateUpdateAsObservable()
                .Subscribe(onNext: _ => {
                    Position = transform.position;
                    Rotation = transform.rotation;
                    cashPreviousPosition();
                }).AddTo(gameObjectComponent: this);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Gives one touch to the foot, and stops the body at a landing.
        /// </summary>
        /// <param name="touch">The touch of a ground or a block.</param>
        /// <param name="rb">The rigidbody of the player.</param>
        void takeTouch(Collision touch, Rigidbody rb) {
            int count = touch.GetContacts(_contacts);
            if (count == 0) {
                return;
            }
            Vector3 normal = zero;
            for (int i = 0; i < count && i < _contacts.Length; i++) {
                normal += _contacts[i].normal;
            }
            normal.Normalize();
            bool landed = _foot.Touch(x: normal.x, y: normal.y, z: normal.z, rise: rb.linearVelocity.y, climbing: DoUpdate.Climbing);
            giveGround();
            if (landed) {
                land(rb: rb);
            }
        }

        /// <summary>
        /// Gives each point of one touch to the walls.
        /// </summary>
        /// <param name="touch">The touch of anything.</param>
        void takeWall(Collision touch) {
            if (touch.rigidbody != null && !touch.rigidbody.isKinematic) {
                return;
            }
            int count = Mathf.Min(touch.GetContacts(_contacts), _contacts.Length);
            for (int i = 0; i < count; i++) {
                Vector3 normal = _contacts[i].normal;
                _walls.Touch(x: normal.x, y: normal.y, z: normal.z);
            }
        }

        /// <summary>
        /// Lets no line between two parts of a wall throw the body off, while it is pushed at the wall.
        /// </summary>
        /// <param name="rb">The rigidbody of the player.</param>
        void holdAtWall(Rigidbody rb) {
            if (DoUpdate.Climbing || DoUpdate.Pushing || Up_Button.isPressed == Down_Button.isPressed) {
                return;
            }
            Vector3 way = Up_Button.isPressed ? transform.forward : -transform.forward, speed = rb.linearVelocity;
            float most = Down_Button.isPressed ? _BACKWARD_SPEED_LIMIT : Y_Button.isPressed || DoUpdate.VirtualControllerMode ? _RUN_SPEED_LIMIT : _FORWARD_SPEED_LIMIT;
            (float x, float z) = _walls.Hold(x: way.x, z: way.z, speed_x: speed.x, speed_z: speed.z, most: most);
            if (x != speed.x || z != speed.z) {
                rb.linearVelocity = new(x: x, y: speed.y, z: z);
            }
        }

        /// <summary>
        /// Gives the part of a way that no wall is in.
        /// </summary>
        /// <param name="way">The way of a push.</param>
        /// <param name="speed">How the body goes now.</param>
        /// <param name="most">How fast it goes at most.</param>
        Vector3 open(Vector3 way, Vector3 speed, float most) {
            (float x, float z) = _walls.Go(x: way.x, z: way.z, speed_x: speed.x, speed_z: speed.z, most: most, gain: 90f * Time.fixedDeltaTime);
            return new Vector3(x: x, y: way.y, z: z);
        }

        /// <summary>
        /// Gives the state of the foot to the update logic. The only place that does it.
        /// </summary>
        void giveGround() {
            DoUpdate.Grounded = _foot.Grounded;
        }

        /// <summary>
        /// Stops the body at a landing, on a ground and on a block in the same way.
        /// </summary>
        /// <param name="rb">The rigidbody of the player.</param>
        void land(Rigidbody rb) {
            SoundSystem.Play(type: SfxClip.Grounded);
            rb.useGravity = true;
            rb.linearVelocity = new(x: 0f, y: 0f, z: 0f);
            // Resets rotate.
            Vector3 angle = transform.eulerAngles;
            angle.x = angle.z = 0f;
            transform.eulerAngles = angle;
            // Calls event handler.
            OnGrounded?.Invoke();
        }

        /// <summary>
        /// Saves position value for the previous n frame.
        /// </summary>
        void cashPreviousPosition() {
            for (int i = PreviousPosition.Length - 1; i > -1; i--) {
                if (i > 0) {
                    PreviousPosition[i] = PreviousPosition[i - 1];
                } else if (i == 0) {
                    PreviousPosition[i] = new Vector3(
                        (float) Round(transform.position.x, 3),
                        (float) Round(transform.position.y, 3),
                        (float) Round(transform.position.z, 3)
                    );
                }
            }
        }

        /// <summary>
        /// Determines whether there was a downward movement in the player's Y position.
        /// </summary>
        /// <returns>True if the Y position decreased or stayed the same; otherwise, false.</returns>
        bool isDown() {
            int fps = Application.targetFrameRate;
            int adjust_value = 9;
            if (fps == 60) adjust_value = 9;
            if (fps == 30) adjust_value = 20;
            float current_y = (float) Round(transform.position.y, 1, MidpointRounding.AwayFromZero);
            float previous_y = (float) Round(PreviousPosition[adjust_value].y, 1, MidpointRounding.AwayFromZero);
            if (current_y > previous_y) {
                return false;
            } else {
                return true;
            }
        }

        /// <summary>
        /// Rotates the player to face the surface directly.
        /// </summary>
        /// <param name="speed">Rotation speed for facing the surface.</param>
        void faceToFace(float speed = 20.0f) {
            float forward_x = (float) Round(transform.forward.x);
            float forward_z = (float) Round(transform.forward.z);
            if (forward_x == 0 && forward_z == 1) { // Positive Z-axis.
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 0, 0), speed * Time.deltaTime); // Gradually rotate.
            } else if (forward_x == 0 && forward_z == -1) { // Negative Z-axis.
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 180, 0), speed * Time.deltaTime); // Gradually rotate.
            } else if (forward_x == 1 && forward_z == 0) { // Positive X-axis.
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 90, 0), speed * Time.deltaTime); // Gradually rotate.
            } else if (forward_x == -1 && forward_z == 0) { // Negative X-axis.
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 270, 0), speed * Time.deltaTime); // Gradually rotate.
            }
        }

        /// <summary>
        /// Handles the changed event from the energy system.
        /// </summary>
        /// <param name="sender">Event source object.</param>
        /// <param name="e">Event arguments.</param>
        void onChanged(object sender, EvtArgs e) {
        }
    }
}