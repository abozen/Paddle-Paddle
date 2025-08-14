# Paddle Game - Local Co-op Mobile Game

A Unity-based local co-op mobile game where two players control a boat with paddles to navigate through water obstacles.

## Game Overview

- **Genre**: Local Co-op, Mobile, Physics-based
- **Players**: 2 players on the same device
- **Objective**: Coordinate paddle inputs to steer the boat through obstacles to reach the finish
- **Core Mechanic**: Left paddle turns right, right paddle turns left, both paddles = straight forward

## Architecture

### Core Systems

1. **BoatController** - Main boat physics and movement
2. **CharacterController** - Character animation management
3. **InputManager** - Touch input handling for mobile
4. **ObstacleBase** - Modular obstacle system
5. **GameManager** - Overall game flow and state
6. **LevelManager** - Level loading and obstacle spawning
7. **CheckpointTrigger** - Checkpoint detection and progression

### Key Features

- **Physics-based boat movement** with realistic water dynamics
- **Character animations** that respond to paddle inputs and boat events
- **Modular obstacle system** for easy extension
- **Checkpoint system** with respawn mechanics
- **Mobile-optimized touch controls**
- **Event-driven architecture** for clean component communication

## Setup Instructions

### 1. Scene Setup

1. Create a new scene or use the existing `PaddleScene.unity`
2. Add a boat GameObject with:
   - `BoatController` component
   - `Rigidbody` component
   - Collider for physics
   - Two paddle transforms (left and right)

3. Add character GameObjects with:
   - `Animator` components
   - Character models (use the existing Ch14/Ch19 models)
   - `CharacterController` component

4. Add UI elements:
   - Left paddle button
   - Right paddle button
   - Game UI panels (pause, game over, victory)

### 2. Component Configuration

#### BoatController Setup
```
Boat Settings:
- Forward Force: 15
- Rotation Force: 8
- Max Speed: 12
- Drag Force: 2
- Angular Drag: 3

Paddle Settings:
- Paddle Cooldown: 0.3
- Paddle Force: 10

Stability:
- Stability Force: 5
- Max Tilt Angle: 45
```

#### CharacterController Setup
```
Animation Parameters:
- IsIdle: "IsIdle"
- IsPaddling: "IsPaddling"
- IsFalling: "IsFalling"
- IsPanicking: "IsPanicking"

Animation Settings:
- Animation Transition Time: 0.1
- Panic Duration: 2.0
```

#### InputManager Setup
```
UI References:
- Left Paddle Button: Assign UI button
- Right Paddle Button: Assign UI button

Input Settings:
- Touch Threshold: 0.1
- Enable Keyboard Input: true (for testing)
```

### 3. Obstacle System

#### Creating New Obstacles

1. Inherit from `ObstacleBase`:
```csharp
public class CustomObstacle : ObstacleBase
{
    protected override void OnBoatCollision(BoatController boat)
    {
        base.OnBoatCollision(boat);
        // Custom collision logic
    }
}
```

2. Configure in Inspector:
   - Damage Force
   - Push Force
   - Effects (sound, particles)
   - Animation settings

#### Available Obstacles

- **RockObstacle**: Static rocks with damage and push force
- **CurrentObstacle**: Water currents that affect boat direction
- **LogObstacle**: Floating logs (to be implemented)

### 4. Level Design

#### Checkpoint System
1. Create checkpoint GameObjects
2. Add `CheckpointTrigger` component
3. Set checkpoint index and trigger radius
4. Configure visual effects

#### Obstacle Placement
1. Use `LevelManager` to define spawn points
2. Set obstacle types and spawn chances
3. Configure difficulty scaling

## Usage Guidelines

### Paddle Controls

- **Left Paddle**: Turns boat right while moving forward
- **Right Paddle**: Turns boat left while moving forward
- **Both Paddles**: Moves straight forward
- **Coordination**: Players must work together to navigate

### Character Animations

- **Idle**: Default seated pose
- **Paddling**: Active when corresponding paddle is used
- **Falling**: Triggered when boat capsizes
- **Panicking**: Triggered on hard collisions

### Game Flow

1. **Start**: Boat positioned at start point
2. **Navigation**: Players coordinate paddle inputs
3. **Checkpoints**: Save progress and respawn points
4. **Obstacles**: Avoid or navigate through water hazards
5. **Finish**: Reach the end point to complete level

## Mobile Optimization

### Touch Controls
- Large, easy-to-tap buttons
- Visual feedback for paddle activation
- Responsive input handling

### Performance
- Efficient physics calculations
- Optimized obstacle spawning
- Mobile-friendly UI scaling

## Extending the System

### Adding New Obstacles
1. Create new class inheriting from `ObstacleBase`
2. Override collision methods as needed
3. Add to `LevelManager` obstacle prefabs array

### Adding New Character Animations
1. Create new animation clips
2. Update `CharacterController` animation parameters
3. Configure animator transitions

### Adding New Level Types
1. Create new level scene
2. Configure `LevelManager` settings
3. Design obstacle placement
4. Set up checkpoints and finish point

## Troubleshooting

### Common Issues

1. **Boat not responding to paddle inputs**
   - Check `InputManager` button assignments
   - Verify `BoatController` component is active
   - Ensure paddle transforms are assigned

2. **Characters not animating**
   - Check animator parameter names match
   - Verify character animator assignments
   - Ensure animation clips are properly configured

3. **Obstacles not spawning**
   - Check `LevelManager` spawn point configuration
   - Verify obstacle prefabs are assigned
   - Check spawn chance settings

4. **Physics issues**
   - Adjust `BoatController` force values
   - Check rigidbody constraints
   - Verify collider setup

## Performance Tips

- Use object pooling for frequently spawned effects
- Optimize obstacle colliders (use triggers where appropriate)
- Limit particle effects on mobile devices
- Use LOD (Level of Detail) for complex models

## Future Enhancements

- Multiplayer networking support
- Procedural level generation
- Power-ups and special abilities
- Weather effects and dynamic water
- Achievement system
- Leaderboards and scoring 