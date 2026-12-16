# **Unity Advanced \- Assignment \#01: NavMesh Obstacle Course**

Maayan Menashe

## **Submission notes**

> * I have no group for this assignment, and i submitted late… oops…. Lior approved it though\! (feel free to ask him about it\!)

## **How to run and test**

> * I didn't do the mouse input thing, so no inputs, but\! there are A LOT of exposed variables you can play with\!  
>   The values: each racer's RacerSettings SO asset (base speed, speed multiplier, special area cost), each stop sign's StopSignController (movement range, speed, starting direction), the area costs in the Navigation window (Areas).

## **The “GamePlay”**

* two AI racers race to the top of the finish pole: Mario (the small capsule) on the left course and Bowser (the BIG capsule) on the mirrored course. Change the values between runs\!\! its fun I swear  
* Area guide (floor colors and path costs):  
* Yellow \- average (cost 2): the base floor (A layer that I made myself of course).  
* Green \- good (cost 1): the cheapest ground to cross.  
* Red \- bad (cost 5): worth avoiding unless the detour is long.  
* Purple \- special (cost 10): very expensive for Mario, but Bowser prices it at 2 in code, so it's like a normal floor for him\!  
* Trampoline: a NavMeshLink that lets a racer jump to the top of the pole, where peach awaits\! (she is not in another castle).  
* Moving stop sign: it moves left and right across the lane and blocks whoever is in front of it using NavMeshObstacle. The racers can't go around it, they stop and wait until it moves away.

>   
>   
>   
>   
> 

## **Design decisions**

> * We just had a class about prefab variants so I made a base racer class and made mario and bowser it’s variants\! We also learned scriptable objects today so I implemented it as well. the racers get reference to a “setting” asset.

> * The pillar’s parent object has a modifier that makes them unwalkable (they are too tall anyway but had to make sure)

> 

> * The stop sign is a parent object of the pole and the sign itself, so when i placed the obstacle component on it it still did not bake around the pole’s base, which was a problem because the pole moves and it looked bad. so\! i also added a modifier that removes it from baking. It moves and when the racers reach it they stop and wait, just like a real stop sign\!

> 

> * I built one side of the course and then made it a prefab and mirrored it with \- transform and I think its kinda cool\!

> * When a racer reaches peach, an event is invoked (OnGoalReached). I thought that a manager for just one event is a bit of an overkill, and a UI manager for just one line of text is extra overkill, so i made a simple listener script that sits on the canvas. It is a csharp action, not any of the unity events, i thought it fit better.

> * I didn't talk about the player’s scripts\! they are awesome and they mainly set the destinations and invoke the event when they reach the goal lol. The cool thing there is that i took the stopping distance from the agent component and used it to know the distance to also invoke the event\!

> * The last script i didn’s talk about is the stop sign’s script. It's small but it has cool things. I mean, it just moves the pole from side to side but I think the calculations were fun\!

>   **TL;DR:**

>   It is 10 am and I've been working on this for well over 11 hours\!\! never doing a group project by myself again\!\!\! Hit play, look at things move in a cool way, then change the parameters and do it again\! it really is kinda fun  
>   I would love to get your honest feedback on this work\! I did put a lot of effort into it, and I really dont care about the grade I just want to improve, so the brutalest of brutal code reviews would be awesome\!  
>   Thank you and enjoy (: