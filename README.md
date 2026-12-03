# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
I had a really odd technical problem when I was trying to figure out the collision of how I wanted the kicking to work. I created the two kicking hitboxes with Is Trigger checked off and I used OnTriggerEnter2D() to call the Kick() method method on the kickable object. However, when I kicked the objects, nothing happened.

I used Debug.Log() to determine where the error was coming from. I started by putting a Debug.Log() inside of the OnTriggerEnter() inside the KickAttack script which printed when I collided with something with the kickable component, showing that the problem wasn't in there. I also looked back at MG6 to verify this, as it had similar code to the 2D final. Then I looked in the kickable script, where I realized that I used the AddForce() method to add the input force to the kickable object. Once I fixed that to change the linearVelocity.X or linearVelocity.Y, it worked out perfectly.

### Milestone 2
I think the hardest technical problem that I had with milestone 2 was figuring out how to make the audio play on a game object that was destroying itself. The audioClip was not playing for the full time if it was attached to the explosionPrefab because the timedDestroy script destroyed the explosionPrefab before it was able to work. 

What I was able to do was instantiate a new audioPrefab that plays the explosionSFX and has the timedDestroy method, with the length equal to the length of the audioClip. The explosion script now instantiates a new audioPrefab that gets the length of the clip and plays it. This makes it so that the clip is no longer tied to the length of the explosion script and now has its own individual timer.

## Playtesting Reports
### Milestone 1
#### Report 1
you did really great here! you even did a lot of the things for milestone 2 as well which is sick. i think the one thing i would say is just to be careful about how difficult it is to move around your space. it can be kinda difficult to get to certain checklist items because the shelves and ground items make it tight to move. this is the most ultimate nitpick of all time though, it's really great.

#### Report 2
this was fun! the jumping physics were so much faster than i expected so that was cool. you already talked about the getting stuck in the floor bug, but yeah that one's there. also, if you jump into the side of a platform, you can press the jump button again to replay the jump animation again. on the same note, you can get stuck on the side of a platform if you hold the directional key inward to the platform. overall, looks pretty good though

### Milestone 2
#### Report 1
appreciate your music choice lol, heres a couple of bugs i found:
the explosion vfx and sfx dont play the full thing (animation clip or audio), they get cut off early
the movement feels a bit sluggish at times, and i was able to jump off the side of a platform which probably shouldn't happen
also for the double kick bug i was able to fix it by using Input.GetKeyDown(KeyCode.Space) rather than Input.GetKey(KeyCode.Space) so the kick only sets the trigger once every time you click space

other than those, it seems pretty good!

#### Report 2
this looks pretty good to me, i dont really have any notes! i wasn't able to see any errors, it looks like you got all the things in the rubric. after playing a couple of rounds i wasn't able to get the can't jump bug, so maybe it's fine? might just be a weird thing with the colliders though idk

i think this is great!

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
