# Day 5: Rhythmic Factory

Initial thoughts are that the solution is a [permutative approach](#permutative-approach) that comes in two stages:

1. Finding all ~~valid~~ productive combinations of three buttons
2. Running those combinations to find their results

The answer is then the sum of the unique results.

This is a naïve approach that we explored first, produced a working result, but wasn't happy with. It almost certainly is not the intended solution for an Advent of Code challenge.

The second run used a [breadth-first search](#breadth-first-search) with a twist: instead of knowing the nodes in advance and searching across them, we have the instructions (buttons) to produce the nodes and do that up to a given depth. Every node has all buttons executed against it.

This is much more satisfactory and got me to flex delegates and curried functions.

## Permutative approach

### Productive combinations

Some buttons don't do anything if the value is `0`, for example `0 [oct]` is `0`, so it seems like we shouldn't start with those. In the example given, none of the numbers found start with `[oct]`, `[bksp]`, or `[/*]`, which implies they're not valid starting buttons, but on closer inspection they just produce the same result as another `<=3`-button combination.

For example, `4: [9][/2]` is the same as `4: [oct][9][/2]`. So they're valid but redundant. We can filter those out as non-productive.

### Button classification

We can classify buttons as productive and non-productive starters, in that case. Productive starters are anything that moves us off `0`:

- straight numbers e.g. `[1]`
- replacements of `0` e.g. `[0->1]`

### Generating productive combinations

A productive combination is therefore any combination that starts with at least one productive starter.

For example, given the buttons `[0->1] [9] [*2] [oct]`, the productive starters are

- `[0->1]`
- `[9]`

The productive starting combinations are therefore:

- `[0->1] [9]`
- `[9] [0->1]`
- `[0->1]`
- `[9]`

*Note that productive starters unused in the starting combination must be made available for the rest of the button sequence combinations.*

The productive combinations under this regime are therefore:

- `[0->1] [9] [*2]`
- `[0->1] [9] [oct]`
- `[9] [0->1] [*2]`
- `[9] [0->1] [oct]`
- `[0->1] [oct] [9]`
- `[0->1] [oct] [*2]`
- `[0->1] [*2] [9]`
- `[0->1] [*2] [oct]`
- `[9] [oct] [0->1]`
- `[9] [oct] [*2]`
- `[9] [*2] [0->1]`
- `[9] [*2] [oct]`

This is a complex consideration. It means first producing a set of permutations of productive starters and then generating tails for each productive starters permutation, which is a different permutation for each. Simpler and acceptably quick would be to produce all permutations and then eliminate any that begin with a non-productive button press.

*A permutative approach starts to look unattractive at this point, but we'll stick to our guns and sort out a naïve approach first. Then we'll reevaluate.*

### Detecting no-ops

Not all buttons will have an effect on the number at the point they're being applied. This happens more than just applying multiplication or division to the starting value of `0`.

- `[oct]` if the number is less than `8`
- `[x->y]` if the number's digits don't contain `x`
- non-productive starters if the number is `0`:
  - `[/x]`
  - `[*x]`
  - `[bksp]`

Detecting these might be slower than simply building and running the permutations blind though. It will certainly be more complex. We'll ignore this.

### Results

This implementation works but I'm not happy with it. Even though it executes in less than a millisecond, it feels like a poor-quality solution.

## Breadth-first search

If I can figure out a breadth-first search approach, I'd be much happier. The starting node would be `0` and would have an edge for each button press, each of which lead to the node with the value of the result. Those nodes get added to the list of reachable values and become the frontier for the next round. At each node on the frontier, we calculate the neighbours by running the edge button presses, adding the *new* neighbours to the list (`HashSet.Add()`, the `bool` result being whether or not it's new). The nodes we calculated during this level would form the new frontier.

### The strategy

Traditionally, breadth-first search would be deployed against a grid, modeled as a graph, where we we traverse the first set of edges and check the nodes for what we're looking for. If we don't find it, we queue up all the nodes connected to those nodes and search those, until we find them or we've hit a depth constraint.

In this case, we don't know the node values; we produce them using the buttons. Each node is subject to a press from each button, which form the edges, and the result of pressing those buttons are the nodes. So the strategy goes:

1. Start with the first node `0` as the frontier until we hit the depth constraint (`3`)
2. Apply every button to each node:
    1. If the result is an as-yet unseen node:
        1. add it to the list of seen nodes
        2. add it to the list of to-be-visited nodes
3. Replace the nodes to be searched (the frontier) with the new list of `to-be-visited` nodes
4. Go to Step 1
5. Add up the seen nodes values

### Button operations as curried delegate functions

Each button operation was defined as a delegate `ButtonOperation Function(button values) => current value => operation to be performed`. Then every button as text was exchanged for its delegate with its parameters already provided.

This pattern: `Function(arg) => arg2 => operation(arg, arg2)` is a *curried function*. This is a function that accrues its parameters over subsequent calls. The first time it is called it is given `arg` and the second time it is given `arg2`. This allows us to examine a button like `[*2]` and replace it with a function `Multiply(buttonValue) => current => current * buttonValue` that has already been given `2` as its `buttonValue` argument. Then the next time we call it we give it the value of the node (e.g. `4`) as its `current` argument and it performs its operation: `2 * 4`.

### Extending to Part Two

Part two requires us to extend this to support any number of button presses but make any operation, that would produce a number greater than four digits, a no-op.

This is easy: we just skip adding the node to the list if its value is over `9999`. We also need our depth loop's condition to also check whether the frontier set is empty, otherwise it will spend several seconds iterating up to `MAX_INT` and doing nothing, having found everything in around 25ms.
