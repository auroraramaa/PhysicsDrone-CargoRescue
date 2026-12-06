# Physics Drone - Cargo Rescue

**Name:** Aurora Rama Jupolli

## About the game

This is a 3D game that I made in Unity using C#. The goal is to pick up six boxes from the lake with a drone and bring them to the delivery area.

The drone has a rope with a magnet. The boxes have different weights, so the player needs to be careful not to break the rope. There is also a whirlwind that makes the game more difficult.

## Controls

| Key | Action |
|---|---|
| Arrow keys | Move the drone |
| Space | Fly up |
| Left Shift | Fly down |
| E | Magnet on/off |
| Mouse | Move the camera |
| R | Restart the game |

## 1. 3D World

I used the Terrain tool in Unity to create mountains, islands and a lake.

I created the water mesh with my own script called `WaterMeshGenerator.cs`. The water has a resolution of 100 in both the X and Z directions. These values can be changed in the Inspector.

I also added a water material to make the lake look more like water.

## 2. Water Waves

I used a sine function to make the water move. The amplitude, frequency and wavelength can be changed in the Inspector.

The formula I used is:

`y = A × sin(2πx/λ - 2πft)`

- A = amplitude
- λ = wavelength
- f = frequency
- t = time
- x = horizontal position

### Validation

I used validation scripts to check the height of the waves, the wavelength and the time of one full wave.

My settings were:

- Amplitude: 0.1 m
- Frequency: 0.32 Hz
- Wavelength: 9 m

The expected period was:

`1 / 0.32 = 3.125 seconds`

| Test | Expected | Measured |
|---|---:|---:|
| Minimum height | -0.100 m | -0.100 m |
| Maximum height | 0.100 m | 0.100 m |
| Wavelength | 9 m | 9.091 m |
| Period | 3.125 s | 3.126 s |

The results were very close to the expected values.

## 3. Hooke's Law

I made the rope using six sphere objects and a LineRenderer. The first point follows an anchor under the drone. The other five points have Rigidbody components and are affected by gravity.

I used Hooke's law to calculate the spring force between the points.

`F = k × ΔL`

Here, k is the spring strength and ΔL is how much the rope stretches.

The forces are applied in opposite directions between the points. I also added damping because the rope was moving too much without it.

### Validation

I stopped the drone from moving during the test so that the rope could hang still.

My settings were:

- Number of points: 6
- Moving points: 5
- Mass of each moving point: 5 kg
- Spring strength: 1500 N/m
- Rest length: 0.6 m
- Damping: 40

I measured the distance between each point.

| Rope segment | Measured length |
|---|---:|
| 1 (top) | 0.764 m |
| 2 | 0.731 m |
| 3 | 0.698 m |
| 4 | 0.665 m |
| 5 (bottom) | 0.633 m |

The expected stretch of the top segment was:

`(5 × 5 × 9.81) / 1500 = 0.164 m`

The measured stretch was:

`0.764 - 0.6 = 0.164 m`

Both results were the same.

The top part was the longest and the bottom part was the shortest. This is because the top part carries more weight.

I also moved the drone sideways to see how the rope moved. The rope started swinging and slowly became stable again.

## 4. Drone Movement

I used the Realistic Drone model from the Unity Asset Store and made my own script to control it.

The drone moves using Rigidbody and AddForce. The arrow keys make the drone tilt in different directions. Space increases the thrust and Left Shift decreases it.

I used this formula to help the drone stay at the same height when it tilts:

`Thrust = mass × gravity / cos(angle)`

I also included the weight of the rope in the calculation and added a correction based on the vertical speed.

The camera follows the drone without following its tilt. The player can also move the camera with the mouse.

I made a separate script to rotate the propellers.

### Validation

I added a test to print the height, tilt angle, thrust and vertical speed in the Console.

The drone weighs 500 kg and the moving rope points weigh 25 kg in total.

| Test | No tilt | With tilt |
|---|---:|---:|
| Tilt | 0° | 44.9° |
| Height | 34.85 m | 34.85 m |
| Thrust | 5150.3 N | 7284.6 N |

The expected thrust without tilt was:

`525 × 9.81 = 5150.25 N`

The expected thrust at 45 degrees was:

`5150.25 / cos(45°) = 7283.6 N`

The measured values were close to the calculations. The drone stayed close to the same height during the tilt test, although the height changed slightly during longer movements.

I also tested picking up boxes. The drone started to sink because of the extra weight.

When I pressed Left Shift, the drone moved down and its downward speed increased. I did not measure the exact downward acceleration separately.

## 5. Magnet

I added a magnet to the bottom of the rope.

When a box is close to the magnet, a force pulls the box towards it. When the box is close enough, a FixedJoint is created to attach it.

It is also possible to pick up more than one box because another box can attach to the previous one.

The magnet can be turned on and off by pressing E. When the magnet is turned off, the joints are removed and the boxes are released.

I tested picking up and dropping boxes during the game.

## 6. Forces and Strength

I created six boxes with three different weights:

- 10 kg
- 50 kg
- 100 kg

The boxes have different colors depending on their weight. I also made a script that places the boxes at random positions on the lake when the game starts.

The rope calculates the tension between each pair of points using the spring force and damping. The weight of the rope and boxes affects this tension.

The highest current tension is shown on the screen together with the maximum allowed force.

The normal breaking limit is 8000 N.

If the tension goes above this limit, the spring connection is removed and the lower part of the rope falls.

### Validation

First, I tested the rope without any boxes. I fixed the drone's position, turned off the magnet and waited until the rope was stable.

The total moving mass of the rope was 25 kg.

Expected force:

`25 × 9.81 = 245.25 N`

The measured force was 245 N.

After that, I picked up a 50 kg box.

Expected force:

`(25 + 50) × 9.81 = 735.75 N`

| Test | Expected | Measured |
|---|---:|---:|
| Without a box | 245.25 N | 245 N |
| With a 50 kg box | 735.75 N | 772 N |

The first result was very close to the expected value. The second result was a little higher. The drone was still moving during the second test, so the rope was not completely still.

I also changed the breaking limit to 200 N to test if the rope would break.

The rope broke, the lower part fell and the Game Over message appeared after two seconds.

I also tested the normal limit of 8000 N during the game. The rope could carry boxes, but it broke when the tension became too high.

After the tests, I changed the limit back to 8000 N.

## 7. Game Logic

I created a colored delivery area on land where the player needs to bring all six boxes.

When a box is dropped inside the delivery area, it is counted as delivered.

The screen shows the number of delivered boxes, magnet status, rope force, maximum force and time.

When all six boxes are delivered, the game shows Mission Completed and the total time.

If the rope breaks, the game shows Game Over and tells the player why the game ended.

The player can restart the game by pressing R.

## 8. Whirlwind

I made my own particle system for the whirlwind using C#.

I used small sphere prefabs with Rigidbody components as water droplets.

The droplets are created with Instantiate and get a random starting velocity upwards. After a few seconds, they are removed with Destroy.

I used AddForce inside FixedUpdate to make the droplets move.

The main forces are:

- Lift force to move the droplets upwards.
- Rotation force to make them move in circles.
- Radial force to control the width of the whirlwind.
- Air resistance to reduce the speed.

The whirlwind is narrow at the bottom and wider at the top. The force values can be changed in the Inspector.

I did not use Unity's built-in Particle System for the whirlwind.

I also made the whirlwind move towards the drone. It can pull the drone and boxes towards it. A warning appears when the whirlwind gets close.

I tested the movement of the droplets, the warning message and the Game Over function.

## Conclusion

During this project, I learned more about physics and how to use it in Unity.

The hardest parts for me were making the rope stable, controlling the drone and picking up heavy boxes.

I had to test different values many times to make the game work better.

The validation tests helped me understand how the physics calculations work and compare them with the results in Unity.