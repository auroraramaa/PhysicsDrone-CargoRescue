# Physics Drone – Cargo Rescue

**Student:** Aurora Rama Jupolli  
**Game engine:** Unity 6.3  
**Programming language:** C#

## 1. Project Description

This project is a 3D physics-based drone game made in Unity. The goal of the game is to rescue six cargo boxes from a lake and deliver them to a delivery area on land.

The drone has a rope with a magnet that can pick up cargo boxes. The boxes have different weights, which affect the drone and the rope. There is also a whirlwind that makes the game more challenging.

## 2. Controls

| Key | Action |
|---|---|
| Arrow keys | Move the drone |
| Space | Fly up |
| Left Shift | Fly down |
| E | Turn the magnet on or off |
| Mouse | Move the camera |
| R | Restart the game |

## 3. 3D World

I created a 3D environment with mountains, islands and a lake using Unity Terrain.

The water mesh was created using my own C# script called WaterMeshGenerator. The width, length and resolution of the mesh can be changed in the Inspector.

## 4. Water Waves

The water uses a sine function to create moving waves.

The wave formula is:

y = A × sin(2πx/λ − 2πft)

A is the amplitude, λ is the wavelength, f is the frequency and t is the time.

The amplitude, frequency and wavelength can be changed in the Inspector.

### Validation

I used a validation script to measure the wave amplitude, wavelength and period.

| Property | Expected | Measured |
|---|---:|---:|
| Minimum height | -0.100 m | -0.100 m |
| Maximum height | 0.100 m | 0.100 m |
| Wavelength | 9 m | 9.091 m |
| Period | 3.125 s | 3.126 s |

The measured values were very close to the expected values.

## 5. Hooke's Law and Rope

The rope consists of six points connected using spring forces. The first point is attached to the drone and the other five points use Rigidbody physics.

Hooke's law is used to calculate the spring force:

F = k × ΔL

Damping is also used to reduce the movement of the rope and make it more stable. A LineRenderer is used to display the rope.

### Validation

The spring strength was 1500 N/m, the rest length was 0.6 m and each moving rope point had a mass of 5 kg.

I temporarily fixed the drone's position and measured the length of each rope segment.

| Rope segment | Measured length |
|---|---:|
| Segment 1 (top) | 0.764 m |
| Segment 2 | 0.731 m |
| Segment 3 | 0.698 m |
| Segment 4 | 0.665 m |
| Segment 5 (bottom) | 0.633 m |

The expected stretch of the top segment was:

ΔL = (5 × 5 × 9.81) / 1500 = 0.164 m

The measured stretch was also 0.164 m.

The top segment was the longest because it carried the weight of the points below it. I also tested the rope by moving the drone horizontally. The rope moved and slowly became stable again because of damping.

## 6. Drone Physics

The drone uses a Rigidbody and moves by applying thrust in its local upward direction.

The arrow keys tilt the drone to move it in different directions. Space increases the thrust and Left Shift decreases it.

The following formula is used to compensate for the tilt:

Thrust = mg / cos(θ)

The calculation also includes the mass of the rope. Vertical velocity correction helps reduce unwanted vertical movement.

The camera follows the drone, and the player can change the camera direction using the mouse. The propellers rotate using a separate script.

The drone model is from the Realistic Drone asset.

### Validation

I tested the drone at different tilt angles and measured its height and thrust.

| Property | Without tilt | With tilt |
|---|---:|---:|
| Tilt angle | 0° | 44.9° |
| Height | 34.85 m | 34.85 m |
| Thrust | 5150.3 N | 7284.6 N |

The expected thrust at 45 degrees was approximately 7284 N.

The results show that the thrust increases when the drone tilts to help maintain its altitude.

I also tested the drone with cargo. The drone started to sink because of the extra weight.

Pressing Left Shift reduced the thrust and made the drone accelerate downwards. The downward acceleration was observed but was not measured separately.

## 7. Magnet and Cargo

The magnet is attached to the bottom of the rope.

When the magnet is active, it attracts nearby cargo boxes using physics forces. When a box is close enough, a FixedJoint connects it to the magnet or to another attached box.

The player can turn the magnet on and off by pressing E.

There are six cargo boxes with three different weight classes:

- 10 kg
- 50 kg
- 100 kg

The boxes have different colors to show their weight classes. Their starting positions are randomly generated on the lake.

I tested picking up and releasing cargo boxes using the magnet.

## 8. Forces and Rope Breaking

The rope calculates the tension between its points. The highest current tension and the maximum allowed force are displayed on the screen in Newtons.

The normal breaking force is 8000 N.

If the tension becomes higher than the allowed force, the spring connection breaks and the lower part of the rope falls. After two seconds, a Game Over message appears.

### Validation

The expected force without cargo was:

F = 25 × 9.81 = 245.25 N

With a 50 kg cargo box, the expected force was:

F = (25 + 50) × 9.81 = 735.75 N

| Test | Expected force | Measured force |
|---|---:|---:|
| Without cargo | 245.25 N | 245 N |
| With 50 kg cargo | 735.75 N | 772 N |

The measurement without cargo was very close to the theoretical value.

The measurement with cargo was taken while the drone was still moving slightly, which can explain the difference.

I also temporarily changed the breaking force to 200 N. The rope broke, the lower part fell and the Game Over message appeared.

I tested rope breaking with the normal limit of 8000 N during gameplay as well.

## 9. Game Logic

The goal is to deliver all six cargo boxes to the marked delivery area on land.

The game displays:

- Number of delivered cargo boxes
- Magnet status
- Current rope force
- Maximum allowed force
- Game timer
- Whirlwind warning

When all six boxes are delivered, a Mission Completed message appears together with the total time.

If the rope breaks or the player or cargo is caught by the whirlwind, the game ends.

The player can restart the game by pressing R.

## 10. Whirlwind

The whirlwind was created using my own particle system instead of Unity's built-in Particle System.

Small water droplets are created using a sphere prefab with a Rigidbody. The droplets have random starting velocities and are destroyed after a certain lifetime.

The whirlwind uses upward, rotational and radial forces to create a funnel shape. Air resistance is also used to control the movement of the droplets.

The whirlwind moves towards the drone and can affect both the drone and cargo boxes.

### Validation

I tested that the droplets move upwards and rotate around the center of the whirlwind. I also tested the movement of the whirlwind, the warning message, the forces on cargo and the Game Over function.

## 11. Conclusion

During this project, I learned how to use physics in Unity and how different forces affect objects.

I worked with gravity, thrust, spring forces, damping, waves and particle movement.

One of the biggest challenges was making the rope stable and controlling the drone while carrying heavy cargo.

The validation tests helped me compare the results in Unity with theoretical physics calculations.

The project combines physics, programming and game development into a playable 3D cargo rescue game.