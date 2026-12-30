// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Germio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Takes away the part of a push that goes into a wall (germio TASK-121). A push at a wall that is a little
    /// off straight sent the body to the side.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class WallPush {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many walls are kept in one step. A corner has two.</summary>
        const int MOST = 4;

        /// <summary>How far off straight up a wall may be. The round foot at an edge is more than that off it.</summary>
        const float UP_MOST = 0.1f;

        /// <summary>From here on two touches are of the same wall.</summary>
        const float SAME = 0.99f;

        /// <summary>From here on a touch is of a wall that was there in the step before. A wall is made of parts, and at the line between two of them a touch is slanted.</summary>
        const float SLANTED = 0.85f;

        /// <summary>Within 31 degrees of straight at a wall there is no push at all. It is the cosine of it.</summary>
        const float STRAIGHT = 0.857f;

        /// <summary>The same in the air, where nothing stops a body that goes to the side: within 60 degrees.</summary>
        const float STRAIGHT_AIR = 0.5f;

        /// <summary>A push that is less than this is nothing.</summary>
        const float LEAST = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The walls of this step, and those that come in for the next one: the way each one looks.</summary>
        (float X, float Z)[] _walls = new (float X, float Z)[MOST], _next = new (float X, float Z)[MOST];

        /// <summary>How many there are of each.</summary>
        int _many, _next_many;

        /// <summary>The walls of the step before this one.</summary>
        (float X, float Z)[] _before = new (float X, float Z)[MOST];

        /// <summary>How many there are of them.</summary>
        int _before_many;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>Gets a value indicating whether the body is at a wall in this step.</summary>
        public bool On { get => _many > 0; }

        /// <summary>Gets or sets a value indicating whether the body is in the air.</summary>
        public bool Flies { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes one touch, for the next step.</summary>
        /// <param name="x">The way the touched face looks, to the east.</param>
        /// <param name="y">The same, up.</param>
        /// <param name="z">The same, to the north.</param>
        public void Touch(float x, float y, float z) {
            if (Math.Abs(y) > UP_MOST || _next_many >= MOST) {
                return;
            }
            float size = (float) Math.Sqrt(x * x + z * z);
            if (size < LEAST) {
                return;
            }
            (float X, float Z) wall = (x / size, z / size);
            for (int i = 0; i < _many; i++) {
                if (wall.X * _walls[i].X + wall.Z * _walls[i].Z > SLANTED) {
                    wall = _walls[i];
                    break;
                }
            }
            for (int i = 0; i < _next_many; i++) {
                if (wall.X * _next[i].X + wall.Z * _next[i].Z > SAME) {
                    return;
                }
            }
            _next[_next_many++] = wall;
        }

        /// <summary>Begins a step. What was touched in the step before is what counts now.</summary>
        /// <param name="sleeping">If the body sleeps. Then nothing is told of its touches, and they are as they were.</param>
        public void Step(bool sleeping) {
            if (sleeping && _next_many == 0) {
                return;
            }
            (_before, _walls, _next) = (_walls, _next, _before);
            (_before_many, _many, _next_many) = (_many, _next_many, 0);
        }

        /// <summary>Gives the speed of a body that is pushed at a wall. It is not thrown off it, and it goes to the side no faster than the push does.</summary>
        /// <param name="x">The push to the east, before anything is taken away from it.</param>
        /// <param name="z">The push to the north.</param>
        /// <param name="speed_x">How fast the body goes to the east.</param>
        /// <param name="speed_z">How fast it goes to the north.</param>
        /// <param name="most">How fast it goes at most where no wall is.</param>
        public (float X, float Z) Hold(float x, float z, float speed_x, float speed_z, float most) {
            for (int i = 0; i < _before_many; i++) {
                (float X, float Z) wall = _before[i];
                float off = speed_x * wall.X + speed_z * wall.Z;
                if (off > 0f && x * wall.X + z * wall.Z < -LEAST) {
                    speed_x -= wall.X * off;
                    speed_z -= wall.Z * off;
                }
            }
            if (!On) {
                return (speed_x, speed_z);
            }
            (float X, float Z) left = Go(x: x, z: z);
            if (left.X == x && left.Z == z) {
                return (speed_x, speed_z);
            }
            float share = (float) Math.Sqrt(left.X * left.X + left.Z * left.Z);
            for (int i = 0; i < _many; i++) {
                (float X, float Z) wall = _walls[i];
                if (x * wall.X + z * wall.Z >= -LEAST) {
                    continue;
                }
                // The way along the wall, and how fast the body goes on it.
                float side = speed_z * wall.X - speed_x * wall.Z, over = Math.Abs(side) - most * share;
                if (over > 0f) {
                    float cut = Math.Sign(side) * over;
                    speed_x += wall.Z * cut;
                    speed_z -= wall.X * cut;
                }
            }
            return (speed_x, speed_z);
        }

        /// <summary>Gives what is left of a push.</summary>
        /// <param name="x">The push to the east. The size of the push is 1.</param>
        /// <param name="z">The push to the north.</param>
        public (float X, float Z) Go(float x, float z) {
            float left_x = x, left_z = z;
            for (int i = 0; i < _many; i++) {
                (float X, float Z) wall = _walls[i];
                float size = (float) Math.Sqrt(left_x * left_x + left_z * left_z), into = -(left_x * wall.X + left_z * wall.Z);
                if (into <= LEAST) {
                    continue;
                }
                if (into >= (Flies ? STRAIGHT_AIR : STRAIGHT) * size) {
                    return (0f, 0f);
                }
                left_x += wall.X * into;
                left_z += wall.Z * into;
            }
            // In a corner the way along one wall may go into the other.
            for (int i = 0; i < _many; i++) {
                if (left_x * _walls[i].X + left_z * _walls[i].Z < -LEAST) {
                    return (0f, 0f);
                }
            }
            return (left_x, left_z);
        }

        /// <summary>Gives what is left of a push. Along a wall it ends at the part of the speed that is for that way.</summary>
        /// <param name="x">The push to the east. The size of the push is 1.</param>
        /// <param name="z">The push to the north.</param>
        /// <param name="speed_x">How fast the body goes to the east.</param>
        /// <param name="speed_z">How fast it goes to the north.</param>
        /// <param name="most">How fast it goes at most where no wall is.</param>
        /// <param name="gain">How much faster the whole push makes it in one step.</param>
        public (float X, float Z) Go(float x, float z, float speed_x, float speed_z, float most, float gain) {
            (float X, float Z) left = Go(x: x, z: z);
            float share = (float) Math.Sqrt(left.X * left.X + left.Z * left.Z);
            if (!On || share < LEAST || (left.X == x && left.Z == z)) {
                return left;
            }
            float room = most * share - (speed_x * left.X + speed_z * left.Z) / share;
            float part = Math.Max(0f, Math.Min(1f, room / (gain * share)));
            return (left.X * part, left.Z * part);
        }
    }
}
