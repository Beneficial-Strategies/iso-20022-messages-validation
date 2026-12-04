# casp: Sale to POI Card Transactions

130 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `casp.001.001.01` | Sale To POI Service Request | 4,436 | 0 | 1 | 302 |
| ✅ | `casp.001.001.02` | Sale To POI Service Request | 6,445 | 0 | 1 | 617 |
| ✅ | `casp.001.001.03` | Sale To POI Service Request | 6,477 | 0 | 1 | 588 |
| ✅ | `casp.001.001.04` | Sale To POI Service Request | 6,708 | 0 | 1 | 620 |
| ✅ | `casp.001.001.05` | Sale To POI Service Request | 7,255 | 0 | 1 | 724 |
| ✅ | `casp.001.001.06` | Sale To POI Service Request | 8,440 | 0 | 1 | 874 |
| ✅ | `casp.001.001.07` | Sale To POI Service Request | 9,615 | 4 | 8 | 1,027 |
| ✅ | `casp.001.001.08` **latest** | Sale To POI Service Request | 10,562 | 4 | 8 | 1,163 |
| ✅ | `casp.002.001.01` | Sale To POI Service Response | 3,764 | 0 | 1 | 300 |
| ✅ | `casp.002.001.02` | Sale To POI Service Response | 5,348 | 0 | 1 | 545 |
| ✅ | `casp.002.001.03` | Sale To POI Service Response | 5,329 | 0 | 1 | 521 |
| ✅ | `casp.002.001.04` | Sale To POI Service Response | 5,432 | 0 | 1 | 537 |
| ✅ | `casp.002.001.05` | Sale To POI Service Response | 5,653 | 0 | 1 | 584 |
| ✅ | `casp.002.001.06` | Sale To POI Service Response | 6,364 | 0 | 1 | 668 |
| ✅ | `casp.002.001.07` | Sale To POI Service Response | 7,511 | 4 | 8 | 815 |
| ✅ | `casp.002.001.08` **latest** | Sale To POI Service Response | 7,986 | 4 | 8 | 883 |
| ✅ | `casp.003.001.01` | Sale To POI Reconciliation Request | 1,112 | 0 | 1 | 86 |
| ✅ | `casp.003.001.02` | Sale To POI Reconciliation Request | 1,449 | 0 | 1 | 129 |
| ✅ | `casp.003.001.03` | Sale To POI Reconciliation Request | 1,450 | 0 | 1 | 125 |
| ✅ | `casp.003.001.04` | Sale To POI Reconciliation Request | 1,440 | 0 | 1 | 125 |
| ✅ | `casp.003.001.05` | Sale To POI Reconciliation Request | 1,403 | 0 | 1 | 126 |
| ✅ | `casp.003.001.06` | Sale To POI Reconciliation Request | 1,590 | 0 | 1 | 148 |
| ✅ | `casp.003.001.07` | Sale To POI Reconciliation Request | 2,653 | 4 | 8 | 277 |
| ✅ | `casp.003.001.08` **latest** | Sale To POI Reconciliation Request | 2,656 | 4 | 8 | 277 |
| ✅ | `casp.004.001.01` | Sale To POI Reconciliation Response | 1,181 | 0 | 1 | 90 |
| ✅ | `casp.004.001.02` | Sale To POI Reconciliation Response | 1,518 | 0 | 1 | 133 |
| ✅ | `casp.004.001.03` | Sale To POI Reconciliation Response | 1,519 | 0 | 1 | 129 |
| ✅ | `casp.004.001.04` | Sale To POI Reconciliation Response | 1,509 | 0 | 1 | 129 |
| ✅ | `casp.004.001.05` | Sale To POI Reconciliation Response | 1,472 | 0 | 1 | 130 |
| ✅ | `casp.004.001.06` | Sale To POI Reconciliation Response | 1,659 | 0 | 1 | 152 |
| ✅ | `casp.004.001.07` | Sale To POI Reconciliation Response | 2,722 | 4 | 8 | 281 |
| ✅ | `casp.004.001.08` **latest** | Sale To POI Reconciliation Response | 2,725 | 4 | 8 | 281 |
| ✅ | `casp.005.001.01` | Sale To POI Session Management Request | 1,354 | 0 | 1 | 113 |
| ✅ | `casp.005.001.02` | Sale To POI Session Management Request | 1,972 | 0 | 1 | 195 |
| ✅ | `casp.005.001.03` | Sale To POI Session Management Request | 1,970 | 0 | 1 | 188 |
| ✅ | `casp.005.001.04` | Sale To POI Session Management Request | 1,954 | 0 | 1 | 188 |
| ✅ | `casp.005.001.05` | Sale To POI Session Management Request | 1,885 | 0 | 1 | 188 |
| ✅ | `casp.005.001.06` | Sale To POI Session Management Request | 2,239 | 0 | 1 | 232 |
| ✅ | `casp.005.001.07` | Sale To POI Session Management Request | 3,303 | 4 | 8 | 361 |
| ✅ | `casp.005.001.08` **latest** | Sale To POI Session Management Request | 3,309 | 4 | 8 | 361 |
| ✅ | `casp.006.001.01` | Sale To POI Session Management Response | 1,948 | 0 | 1 | 189 |
| ✅ | `casp.006.001.02` | Sale To POI Session Management Response | 2,743 | 0 | 1 | 293 |
| ✅ | `casp.006.001.03` | Sale To POI Session Management Response | 4,252 | 0 | 2 | 430 |
| ✅ | `casp.006.001.04` | Sale To POI Session Management Response | 4,216 | 0 | 2 | 430 |
| ✅ | `casp.006.001.05` | Sale To POI Session Management Response | 4,054 | 0 | 2 | 431 |
| ✅ | `casp.006.001.06` | Sale To POI Session Management Response | 4,929 | 0 | 2 | 541 |
| ✅ | `casp.006.001.07` | Sale To POI Session Management Response | 7,057 | 8 | 16 | 799 |
| ✅ | `casp.006.001.08` **latest** | Sale To POI Session Management Response | 7,072 | 8 | 16 | 799 |
| ✅ | `casp.007.001.01` | Sale To POI Administrative Request | 1,109 | 0 | 1 | 85 |
| ✅ | `casp.007.001.02` | Sale To POI Administrative Request | 1,446 | 0 | 1 | 128 |
| ✅ | `casp.007.001.03` | Sale To POI Administrative Request | 1,447 | 0 | 1 | 124 |
| ✅ | `casp.007.001.04` | Sale To POI Administrative Request | 1,437 | 0 | 1 | 124 |
| ✅ | `casp.007.001.05` | Sale To POI Administrative Request | 1,400 | 0 | 1 | 125 |
| ✅ | `casp.007.001.06` | Sale To POI Administrative Request | 1,587 | 0 | 1 | 147 |
| ✅ | `casp.007.001.07` | Sale To POI Administrative Request | 2,650 | 4 | 8 | 276 |
| ✅ | `casp.007.001.08` **latest** | Sale To POI Administrative Request | 2,653 | 4 | 8 | 276 |
| ✅ | `casp.008.001.01` | Sale To POI Administrative Response | 1,112 | 0 | 1 | 86 |
| ✅ | `casp.008.001.02` | Sale To POI Administrative Response | 1,449 | 0 | 1 | 129 |
| ✅ | `casp.008.001.03` | Sale To POI Administrative Response | 1,450 | 0 | 1 | 125 |
| ✅ | `casp.008.001.04` | Sale To POI Administrative Response | 1,440 | 0 | 1 | 125 |
| ✅ | `casp.008.001.05` | Sale To POI Administrative Response | 1,403 | 0 | 1 | 126 |
| ✅ | `casp.008.001.06` | Sale To POI Administrative Response | 1,590 | 0 | 1 | 148 |
| ✅ | `casp.008.001.07` | Sale To POI Administrative Response | 2,653 | 4 | 8 | 277 |
| ✅ | `casp.008.001.08` **latest** | Sale To POI Administrative Response | 2,656 | 4 | 8 | 277 |
| ✅ | `casp.009.001.01` | Sale To POI Report Request | 1,129 | 0 | 1 | 87 |
| ✅ | `casp.009.001.02` | Sale To POI Report Request | 1,466 | 0 | 1 | 130 |
| ✅ | `casp.009.001.03` | Sale To POI Report Request | 1,467 | 0 | 1 | 126 |
| ✅ | `casp.009.001.04` | Sale To POI Report Request | 1,457 | 0 | 1 | 126 |
| ✅ | `casp.009.001.05` | Sale To POI Report Request | 1,420 | 0 | 1 | 127 |
| ✅ | `casp.009.001.06` | Sale To POI Report Request | 1,607 | 0 | 1 | 149 |
| ✅ | `casp.009.001.07` | Sale To POI Report Request | 2,670 | 4 | 8 | 278 |
| ✅ | `casp.009.001.08` **latest** | Sale To POI Report Request | 2,673 | 4 | 8 | 278 |
| ✅ | `casp.010.001.01` | Sale To POI Report Response | 1,955 | 0 | 1 | 154 |
| ✅ | `casp.010.001.02` | Sale To POI Report Response | 2,707 | 0 | 1 | 264 |
| ✅ | `casp.010.001.03` | Sale To POI Report Response | 2,702 | 0 | 1 | 254 |
| ✅ | `casp.010.001.04` | Sale To POI Report Response | 2,711 | 0 | 1 | 258 |
| ✅ | `casp.010.001.05` | Sale To POI Report Response | 6,952 | 0 | 2 | 697 |
| ✅ | `casp.010.001.06` | Sale To POI Report Response | 7,847 | 0 | 2 | 803 |
| ✅ | `casp.010.001.07` | Sale To POI Report Response | 10,057 | 8 | 16 | 1,079 |
| ✅ | `casp.010.001.08` **latest** | Sale To POI Report Response | 10,535 | 8 | 16 | 1,147 |
| ✅ | `casp.011.001.01` | Sale To POI Abort | 1,220 | 0 | 1 | 102 |
| ✅ | `casp.011.001.02` | Sale To POI Abort | 1,558 | 0 | 1 | 145 |
| ✅ | `casp.011.001.03` | Sale To POI Abort | 1,558 | 0 | 1 | 140 |
| ✅ | `casp.011.001.04` | Sale To POI Abort | 1,546 | 0 | 1 | 140 |
| ✅ | `casp.011.001.05` | Sale To POI Abort | 1,501 | 0 | 1 | 140 |
| ✅ | `casp.011.001.06` | Sale To POI Abort | 1,691 | 0 | 1 | 162 |
| ✅ | `casp.011.001.07` | Sale To POI Abort | 2,754 | 4 | 8 | 291 |
| ✅ | `casp.011.001.08` **latest** | Sale To POI Abort | 2,757 | 4 | 8 | 291 |
| ✅ | `casp.012.001.01` | Sale To POI Event Notification | 1,450 | 0 | 1 | 131 |
| ✅ | `casp.012.001.02` | Sale To POI Event Notification | 1,961 | 0 | 1 | 196 |
| ✅ | `casp.012.001.03` | Sale To POI Event Notification | 1,959 | 0 | 1 | 189 |
| ✅ | `casp.012.001.04` | Sale To POI Event Notification | 1,943 | 0 | 1 | 189 |
| ✅ | `casp.012.001.05` | Sale To POI Event Notification | 1,874 | 0 | 1 | 189 |
| ✅ | `casp.012.001.06` | Sale To POI Event Notification | 2,228 | 0 | 1 | 233 |
| ✅ | `casp.012.001.07` | Sale To POI Event Notification | 3,292 | 4 | 8 | 362 |
| ✅ | `casp.012.001.08` **latest** | Sale To POI Event Notification | 3,298 | 4 | 8 | 362 |
| ✅ | `casp.013.001.01` | Sale To POI Message Rejection | 98 | 0 | 0 | 5 |
| ✅ | `casp.013.001.02` **latest** | Sale To POI Message Rejection | 98 | 0 | 0 | 5 |
| ✅ | `casp.014.001.01` | Sale To POI Message Status Request | 1,141 | 0 | 1 | 86 |
| ✅ | `casp.014.001.02` | Sale To POI Message Status Request | 1,478 | 0 | 1 | 129 |
| ✅ | `casp.014.001.03` | Sale To POI Message Status Request | 1,479 | 0 | 1 | 125 |
| ✅ | `casp.014.001.04` | Sale To POI Message Status Request | 1,469 | 0 | 1 | 125 |
| ✅ | `casp.014.001.05` | Sale To POI Message Status Request | 1,432 | 0 | 1 | 126 |
| ✅ | `casp.014.001.06` | Sale To POI Message Status Request | 1,619 | 0 | 1 | 148 |
| ✅ | `casp.014.001.07` | Sale To POI Message Status Request | 2,682 | 4 | 8 | 277 |
| ✅ | `casp.014.001.08` **latest** | Sale To POI Message Status Request | 2,685 | 4 | 8 | 277 |
| ✅ | `casp.015.001.01` | Sale To POI Message Status Response | 3,002 | 0 | 1 | 236 |
| ✅ | `casp.015.001.02` | Sale To POI Message Status Response | 4,172 | 0 | 1 | 414 |
| ✅ | `casp.015.001.03` | Sale To POI Message Status Response | 4,159 | 0 | 1 | 396 |
| ✅ | `casp.015.001.04` | Sale To POI Message Status Response | 4,226 | 0 | 1 | 408 |
| ✅ | `casp.015.001.05` | Sale To POI Message Status Response | 4,384 | 0 | 1 | 444 |
| ✅ | `casp.015.001.06` | Sale To POI Message Status Response | 4,960 | 0 | 1 | 513 |
| ✅ | `casp.015.001.07` | Sale To POI Message Status Response | 6,079 | 4 | 8 | 654 |
| ✅ | `casp.015.001.08` **latest** | Sale To POI Message Status Response | 6,436 | 4 | 8 | 705 |
| ✅ | `casp.016.001.01` | Sale To POI Device Request | 1,985 | 0 | 1 | 222 |
| ✅ | `casp.016.001.02` | Sale To POI Device Request | 2,320 | 0 | 1 | 265 |
| ✅ | `casp.016.001.03` | Sale To POI Device Request | 2,316 | 0 | 1 | 254 |
| ✅ | `casp.016.001.04` | Sale To POI Device Request | 2,291 | 0 | 1 | 254 |
| ✅ | `casp.016.001.05` | Sale To POI Device Request | 2,194 | 0 | 1 | 248 |
| ✅ | `casp.016.001.06` | Sale To POI Device Request | 2,405 | 0 | 1 | 270 |
| ✅ | `casp.016.001.07` | Sale To POI Device Request | 3,468 | 4 | 8 | 399 |
| ✅ | `casp.016.001.08` **latest** | Sale To POI Device Request | 3,471 | 4 | 8 | 399 |
| ✅ | `casp.017.001.01` | Sale To POI Device Response | 1,367 | 0 | 1 | 127 |
| ✅ | `casp.017.001.02` | Sale To POI Device Response | 1,702 | 0 | 1 | 170 |
| ✅ | `casp.017.001.03` | Sale To POI Device Response | 1,702 | 0 | 1 | 165 |
| ✅ | `casp.017.001.04` | Sale To POI Device Response | 1,689 | 0 | 1 | 165 |
| ✅ | `casp.017.001.05` | Sale To POI Device Response | 1,636 | 0 | 1 | 166 |
| ✅ | `casp.017.001.06` | Sale To POI Device Response | 1,832 | 0 | 1 | 188 |
| ✅ | `casp.017.001.07` | Sale To POI Device Response | 2,895 | 4 | 8 | 317 |
| ✅ | `casp.017.001.08` **latest** | Sale To POI Device Response | 2,898 | 4 | 8 | 317 |

[All areas](../MessageCoverage.md)
