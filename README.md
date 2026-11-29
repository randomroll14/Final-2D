# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
I had a really odd technical problem when I was trying to figure out the collision of how I wanted the kicking to work. I created the two kicking hitboxes with Is Trigger checked off and I used OnTriggerEnter2D() to call the Kick() method method on the kickable object. However, when I kicked the objects, nothing happened.

I used Debug.Log() to determine where the error was coming from. I started by putting a Debug.Log() inside of the OnTriggerEnter() inside the KickAttack script which printed when I collided with something with the kickable component, showing that the problem wasn't in there. I also looked back at MG6 to verify this, as it had similar code to the 2D final. Then I looked in the kickable script, where I realized that I used the AddForce() method to add the input force to the kickable object. Once I fixed that to change the linearVelocity.X or linearVelocity.Y, it worked out perfectly.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
you did really great here! you even did a lot of the things for milestone 2 as well which is sick. i think the one thing i would say is just to be careful about how difficult it is to move around your space. it can be kinda difficult to get to certain checklist items because the shelves and ground items make it tight to move. this is the most ultimate nitpick of all time though, it's really great.

#### Report 2
this was fun! the jumping physics were so much faster than i expected so that was cool. you already talked about the getting stuck in the floor bug, but yeah that one's there. also, if you jump into the side of a platform, you can press the jump button again to replay the jump animation again. on the same note, you can get stuck on the side of a platform if you hold the directional key inward to the platform. overall, looks pretty good though

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)