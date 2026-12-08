# Day 3: Foggy Forest

## Log: after solving Part 1

This one definitely didn't feel right. Days 1 and 2 I solved with solutions that came to me immediately, felt right, and worked without needing to debug them. This one I took two runs at and the solution doesn't feel nice. It feels I was supposed to either build a tree (which I kind of did but not really) or employ a purely mathematical solution. My solution is quick and easy to grok, but feels naïve.

Part 2 has nailed that home, as my pseudo-tree-walking solution doesn't extend naturally to the idea of rotated squares.

I think the better solution, that works for both parts, is to take each point as a potential top-left and walk left, finding each point and recording those as potential top-edges. Then go through a process of rotating the line 90 degress anticlockwise and seeing if there's a tree on the end. Do that four times? That's a square, pal. Then the extension to fit part 2 replaces walking right with connecting to all trees to the right and down (>= x and > y).

## Log: after re-solving Part 1

This works great for Part 1 and is actually way quicker, which I didn't expect. The tree-walking method solved Part 1 in ~60~65ms to the square-building method's 30~35ms

## Log: after solving Part 2

Perfect. In terms of functional code, the extension to meet Part 2 was a one-character change:

```diff
-        var topEdges = trees.Where(otherTree => otherTree.Y == tree.Y && otherTree.X > tree.X)
+        var topEdges = trees.Where(otherTree => otherTree.Y >= tree.Y && otherTree.X > tree.X)
             .Select(otherTree => new Edge(tree, otherTree));
```

Since the two sets of validations provided by the task don't work together (there are rotated squares in the Part 1 validations), I produced the extension change in a separate file `app2.cs`.
