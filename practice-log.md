# Practice log

Interview: Jan 14, 2027 (2 coding rounds, 1 system design, no AI tools allowed).
Status: [ ] to do, [x] solved with tests, [r] redo.

## Done (Easy)
- [x] 605 Can Place Flowers (Array, Greedy)
- [x] 1071 Greatest Common Divisor of Strings (Math, String)
- [x] 1431 Kids With the Greatest Number of Candies (Array)
- [x] 1768 Merge Strings Alternately (Two Pointers)

## Arrays and hashing
- [ ] 560 Subarray Sum Equals K (prefix sum + hash map)
- [x] 319 Bulb Switcher (math: odd divisor count = perfect squares; redo from memory)
- [x] 15 3Sum (needed hints on first try, redo from memory)
- [x] 49 Group Anagrams (sorted key and count key; redo from memory)
- [x] 217 Contains Duplicate (brute force first, then HashSet; redo from memory)
- [x] 219 Contains Duplicate II (last-index map and window set; redo from memory)

## Sliding window
- [x] 3 Longest Substring Without Repeating Characters (last-seen map; redo from memory)
- [x] 76 Minimum Window Substring (need/window counts; redo from memory)

## Binary search
- [ ] 1011 Capacity To Ship Packages Within D Days
- [ ] 875 Koko Eating Bananas

## Trees and BFS/DFS
- [ ] 103 Binary Tree Zigzag Level Order Traversal
- [ ] 124 Binary Tree Maximum Path Sum
- [ ] 236 Lowest Common Ancestor of a Binary Tree

## Graphs
- [ ] 200 Number of Islands (redo from memory, DFS and BFS)
- [ ] 207 Course Schedule (Kahn)
- [ ] 210 Course Schedule II
- [ ] 1462 Course Schedule IV (reachability, edge a -> b)
- [ ] 695 Max Area of Island (Sink returns the count)

## Heaps and intervals
- [ ] 56 Merge Intervals
- [ ] 253 Meeting Rooms II
- [ ] 215 Kth Largest Element in an Array
- [ ] 239 Sliding Window Maximum (not started)
- [ ] 23 Merge k Sorted Lists (not started)
- [ ] 218 The Skyline Problem

## Backtracking and strings
- [ ] 78 Subsets (take/skip + undo, save a copy)
- [ ] 90 Subsets II (sort, skip copies after skipping a value)
- [ ] 46 Permutations
- [ ] 79 Word Search
- [ ] 273 Integer to English Words
- [ ] 10 Regular Expression Matching

## Design (LLD, write in C#)
- [x] 146 LRU Cache, basic version (redo from memory)
- [x] Thread-safe generic LRU cache + TTL (redo from memory, explain lock vs RW lock)
- [x] 460 LFU Cache (redo from memory: freq buckets + minFreq)
- [ ] Sliding window rate limiter per user (redo from memory; explain fixed vs sliding vs token bucket)
- [ ] Rate limiter (token bucket) variant
- [ ] 359 Logger Rate Limiter (next-allowed time per message)
- [ ] 362 Design Hit Counter (queue, then 300-bucket circular array)
- [x] Per-key ordered executor: chaining, global semaphore, retries, backpressure (redo from memory Dec 28, timed 45 min)
