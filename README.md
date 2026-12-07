# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
While working on this final I was stumped by a few things a couple of times. The biggest issue I remember having was my code wasn't calling the attack animation trigger. I was very confused as to why this was happening, because I reviewed other Minigames and in class assignments to compare the animation code. After taking a closer look I realized I was calling the name of the animation rather than the trigger. So in this specific case I was calling "attack" (which was my kick animation name) instead of "kick" which was my actual trigger. This was quite the silly mistake I made, but even the simpleist mistakes can be very hard to figure out sometimes (especially when working when I should have been sleeping...).

### Milestone 2
While working on the final there were some situations where some weird things were happening. The problem I was having wasn't even with the code or involved with the code at all! The problem was in Unity itself weirdly enough, When I tried to make new UI to keep track of all of the items that the player has kicked the code would work but it wouldn't display. Then I spent the next 15-30 minutes troubleshooting but nothing was working, and it was soo weird because the correct lines were showing up in the inspector like "uncommon" and "rare" but the text wasn't displaying it. So in the midst of my despair I thought of just remaking the text boxes which worked because of course it did.

I genuinely cant think of what went wrong. The only note worthy thing that I did was I copied the UI from the Timer parent UI object. But I renamed everything and set it all up correctly in the inspector, so I don't know why it wasn't working. I think the weirdest part is after I copied and pasted the new UI the only timer text Ui also wasn't working. The same type of thing happened when I was trying to implement the particles. I made a particle system and added the material that was provided in the explosion file. But the particles wouldnt show up. After looking closer I realized they were showing up behind the background tilemap. Even after changing the sorting layer NOTHING CHANGED so in my rage I deleted it and made a new one with the EXACT same components and it worked this time... 

## Playtesting Reports
### Milestone 1
#### Report 1
Playtest report for Yahir:
It was very cool to play a 3d game. I like how you decorated the terrain it looks very nice. You seem to all of the requirements as well! 

#### Report 2
Playtest for Xueyi:
I didn't find any issues with your game. It appears that all of the features are here, and I really liked the way you decorated.
### Milestone 2
#### Report 1
Playtest report for Yahir:
I really liked your decoration it was a nice enclosed area which didn't encourage me to run off to somewhere that isn't part of the game. If I was to change one thing about your game I would move the timer to the right side of the screen so it doesn't clash with the UI that displays the amount of common, uncommon, and rare items.

#### Report 2
Playtest report for Blazer(discord ID):
I liked the design of your game and I liked all of the objects you used. I ended up using 2 of the same sprites for my objects! Also everything seems to be working just fine which I would say is a tad more important than everything else mentioned. 
## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
