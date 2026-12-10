# Day 4: Perilous Pier

This one seemed relatively simple — part one at least. The problem boils down to whether, if you treat `?` as a wildcard, the string can fold in on itself a given number of times. I called it folding, you could call it slicing or something.

## The Folding Method

If you take the barcode

```text
abababab
```

Then you can fold that into twos and the characters match in each fold:

```text
ab
ab
ab
ab
```

But if you fold it into threes it doesn't:

```text
aba
bab
ab
```

### An example from the task: `rgbrgbrgbr`

`rgbrgbrgbr`, from the task, goes like this:

Folded into ones:

```text
r
g
b
r
g
b
r
g
b
r
```

That's a big fat ❌

Folded into twos:

```text
rg
br
gb
rg
br
```

That's a big fat ❌ too!

But threes?

```text
rgb
rgb
rgb
r
```

Bingo! ✅

### An example with `?`s: `o??v???y`

We'll skip ones and go straight to twos, since we know ones only goes if all the characters are the same:

```text
o?
?v
??
?y
```

Nope ❌ `v` and `y` are not the same.

Threes:

```text
o??
v??
?y
```

Nope ❌ `o` and `v` are not the same.

Fours:

```text
o??v
???y
```

Nope ❌ `v` and `y` are not the same.

Fives:

```text
o??v?
??y
```

That's a hit ✅! None of the characters clash; they all pair with wildcards.

### The algorithm

Starting with `x = 1`, where `x` is the folding point we're testing, and ending with the `x =` number of characters in the barcode, we step through in groups that size and check whether each character is the same as the last. If it doesn't, we call it there and move on to the next `x`. If we hit the end of the string, we move forward a character and step through again, repeating until we've moved the starting character through the step size.

So for `aaaaaaaa`:

1. Check folding of `1`:
    1. Starting with the `first` character: `a`
       1. First character `a`, nothing to compare to, store `a` as the comparison character
       2. Move forward `1`: Second character `a`, matches `a`, continue
       3. Move forward `1`: Third character `a`, matches `a`, continue
       4. Move forward `1`: Fourth character `a`, matches `a`, continue
       5. Move forward `1`: Fifth character `a`, matches `a`, continue
       6. Move forward `1`: Sixth character `a`, matches `a`, continue
       7. Move forward `1`: Seventh character `a`, matches `a`, continue
       8. Move forward `1`: Eighth character `a`, matches `a`, continue
       9. No more characters to compare
    2. Only asked to check `1`, return `true`
2. We got `true`, so it folds into `1`.

For `abababab`:

1. Check folding of `1`:
    1. Starting with the `first` character: `a`
        1. First character `a`, nothing to compare to, store `a` as the comparison character
        2. Second character `b`, does not match `a`, return `false`
2. Check folding of `2`:
    1. Starting with the `first` character: `a`
        1. First character `a`, nothing to compare to, store `a` as the comparison character
        2. Move forward `2`: Third character `a`, matches `a`, continue
        3. Move forward `2`: Fifth character `a`, matches `a`, continue
        4. Move forward `2`: Seventh character `a`, matches `a`, continue
        5. No more characters to compare
    2. Starting with the `second` character: `b`
        1. Second character `b`, nothing to compare to, store `b` as the comparison character
        2. Move forward `2`: Fourth character `b`, matches `b`, continue
        3. Move forward `2`: Sixth character `b`, matches `b`, continue
        4. Move forward `2`: Eighth character `b`, matches `b`, continue
        5. No more characters to compare
    3. Only asked to check `2`, return `true`
3. We got `true`, so it folds into `2`

For `ab?d??cd`:

1. Check folding of `1`:
    1. Starting with the `first` character: `a`
        1. First character `a`, nothing to compare to, store `a` as the comparison character
        2. Second character `b`, does not match `a`, return `false`
2. Check folding of `2`:
    1. Starting with the `first` character: `a`
        1. First character `a`, nothing to compare to, store `a` as the comparison character
        2. Move forward `2`: Third character `?`, is wildcard, continue
        3. Move forward `2`: Fifth character `?`, is wildcard, continue
        4. Move forward `2`: Seventh character `c`, does not match `a`, return `false`
3. Check folding of `3`:
    1. Starting with the `first` character: `a`
       1. First character `a`, nothing to compare to, store `a` as the comparison character
       2. Move forward `3`: Fourth character `d`, does not match `a`, return `false`
4. Check foldering of `4`:
    1. Starting with the `first` character: `a`
        1. First character `a`, nothing to compare to, store `a` as the comparison character
        2. Move forward `4`: Fifth character `?`, is wildcard, continue
        3. No more characters to compare
    2. Starting with the `second` character: `b`
        1. Second character `b`, nothing to compare to, store `b` as the comparison character
        2. Move forward `4`: Sixth character `?`, is wildcard, continue
        3. No more characters to compare
    3. Starting with the `third` character: `?`
        1. Third character `?`, is wildcard, continue
        2. Move forward `4`: Seventh character `c`, nothing to compare to, store `c` as the comparison character
        3. No more characters to compare
    4. Starting with the `fourth` character: `d`
        1. Fourth character `d`, nothing to compare to, store `d` as the comparison character
        2. Move forward `4`: Eighth character `d`, matches `d`, continue
        3. No more characters to compare
    5. Only asked to check `4`, return `true`
5. We got `true`, so it folds into `4`

## Part 2: Big Barcode

Very simple. The solution for Part 1 already works for this, so the only code changes are around how the barcode is prepared. Instead of looping through the barcodes adding the result for each, the barcodes are joined into a single string.

The new method doesn't produce the same result for the old validations, so this needs to be its own implementation and is done in `app2.cs`.
