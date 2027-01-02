# Practice log

Interview: Jan 14, 2027 (2 coding rounds, 1 system design, no AI tools allowed).
Status: [ ] not covered yet, [x] covered with Claude and in the repo with tests (still to revise), [r] redone from memory with notes closed.
When you redo an item cleanly, change [x] to [r]. Anything left as [x] is a revision candidate. Dates show when it was covered.

## Done (Easy)
- [x] 605 Can Place Flowers (Array, Greedy)
- [x] 1071 Greatest Common Divisor of Strings (Math, String)
- [x] 1431 Kids With the Greatest Number of Candies (Array)
- [x] 1768 Merge Strings Alternately (Two Pointers)

## Arrays and hashing
- [x] 560 Subarray Sum Equals K (prefix sum + hash map, seed {0:1}) - covered Dec 30
- [x] 319 Bulb Switcher (math: odd divisor count = perfect squares; redo from memory)
- [x] 15 3Sum (needed hints on first try, redo from memory)
- [x] 49 Group Anagrams (sorted key and count key; redo from memory)
- [x] 217 Contains Duplicate (brute force first, then HashSet; redo from memory)
- [x] 219 Contains Duplicate II (last-index map and window set; redo from memory)

## Sliding window
- [x] 3 Longest Substring Without Repeating Characters (last-seen map; redo from memory)
- [x] 76 Minimum Window Substring (need/window counts; redo from memory)

## Binary search
- [x] 33 Search in Rotated Sorted Array (one half is always sorted) - covered Dec 30
- [x] 1539 Kth Missing Positive Number (missing = arr[i]-(i+1), answer lo + k) - covered Dec 30
- [x] 50 Pow(x, n) (halve the power, long for int.MinValue) - covered Dec 30
- [ ] 1011 Capacity To Ship Packages Within D Days
- [ ] 875 Koko Eating Bananas

## Trees and BFS/DFS
- [x] 103 Binary Tree Zigzag Level Order Traversal (BFS, place by index) - covered Dec 28
- [ ] 124 Binary Tree Maximum Path Sum
- [ ] 236 Lowest Common Ancestor of a Binary Tree

## Graphs
- [x] 200 Number of Islands (DFS and BFS, iterative sink) - covered Dec 28
- [x] 207 Course Schedule (Kahn) - covered Dec 28
- [x] 210 Course Schedule II (record at dequeue) - covered Dec 28
- [x] 1462 Course Schedule IV (reachability, edge a -> b) - covered Dec 28
- [x] 695 Max Area of Island (sink returns the count) - covered Dec 28

## Heaps and intervals
- [x] 56 Merge Intervals (sort by start, hold current, end = max, add last current after loop) - covered Dec 31
- [ ] 253 Meeting Rooms II
- [x] 215 Kth Largest Element in an Array (min-heap of size k, top is the answer; sort alternative) - covered Dec 31
- [x] 239 Sliding Window Maximum (monotonic deque of indices; expire front, pop smaller from back) - covered Dec 31
- [x] 23 Merge k Sorted Lists (min-heap of list fronts, remove smallest, push node.next, dummy head) - covered Dec 31
- [ ] 218 The Skyline Problem

## Backtracking and strings
- [x] 78 Subsets (take/skip + undo, save a copy) - covered Dec 28
- [ ] 90 Subsets II (sort, skip copies after skipping a value)
- [ ] 46 Permutations
- [ ] 79 Word Search
- [ ] 273 Integer to English Words
- [ ] 10 Regular Expression Matching

## Microsoft list picks (added Jan 1, one per sitting, spaced out)
- [x] 20 Valid Parentheses (stack: push openers, pop and match on closers, empty at the end) - covered Jan 1
- [x] 11 Container With Most Water (two pointers from the ends, always move the shorter line) - covered Jan 1
- [x] 234 Palindrome Linked List (slow and fast to the middle, reverse second half, compare, restore) - covered Jan 1
- [x] 31 Next Permutation (pivot = first dip from the right, swap with smallest bigger, reverse the tail) - covered Jan 1
- [x] 7 Reverse Integer (x % 10 and x / 10, check overflow BEFORE multiplying, never negate x) - covered Jan 1
- [ ] Second tier, later: 169 Majority Element, 48 Rotate Image, 707 Design Linked List, 720 Longest Word in Dictionary

## Design (LLD, write in C#)
- [x] 146 LRU Cache, basic version (redo from memory)
- [x] Thread-safe generic LRU cache + TTL (redo from memory, explain lock vs RW lock)
- [x] 460 LFU Cache (redo from memory: freq buckets + minFreq)
- [x] Sliding window rate limiter per user (explain fixed vs sliding vs token bucket) - covered Dec 30
- [x] Rate limiter (token bucket) variant (lazy refill, double tokens, update lastRefill on every call) - covered Dec 31
- [x] 359 Logger Rate Limiter (next-allowed time per message) - covered Dec 30
- [x] 362 Design Hit Counter (queue, then 300-bucket circular array) - covered Dec 30
- [x] In-memory key-value store with TTL (absolute ExpiresAt, lazy expiry on read plus sweep, one lock, injected clock) - covered Dec 31
- [x] Per-key ordered executor: chaining, global semaphore, retries, backpressure (redo from memory Dec 28, timed 45 min)
