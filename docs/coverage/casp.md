# casp: Sale to POI Card Transactions

130 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `casp.001.001.01` | Sale To POI Service Request | 4,436 | 0 | 303 |
| ✅ | `casp.001.001.02` | Sale To POI Service Request | 6,445 | 0 | 618 |
| ✅ | `casp.001.001.03` | Sale To POI Service Request | 6,477 | 0 | 589 |
| ✅ | `casp.001.001.04` | Sale To POI Service Request | 6,708 | 0 | 621 |
| ✅ | `casp.001.001.05` | Sale To POI Service Request | 7,255 | 0 | 725 |
| ✅ | `casp.001.001.06` | Sale To POI Service Request | 8,440 | 0 | 875 |
| ✅ | `casp.001.001.07` | Sale To POI Service Request | 9,615 | 4 | 1,031 |
| ✅ | `casp.001.001.08` **latest** | Sale To POI Service Request | 10,562 | 4 | 1,167 |
| ✅ | `casp.002.001.01` | Sale To POI Service Response | 3,764 | 0 | 301 |
| ✅ | `casp.002.001.02` | Sale To POI Service Response | 5,348 | 0 | 546 |
| ✅ | `casp.002.001.03` | Sale To POI Service Response | 5,329 | 0 | 522 |
| ✅ | `casp.002.001.04` | Sale To POI Service Response | 5,432 | 0 | 538 |
| ✅ | `casp.002.001.05` | Sale To POI Service Response | 5,653 | 0 | 585 |
| ✅ | `casp.002.001.06` | Sale To POI Service Response | 6,364 | 0 | 669 |
| ✅ | `casp.002.001.07` | Sale To POI Service Response | 7,511 | 4 | 819 |
| ✅ | `casp.002.001.08` **latest** | Sale To POI Service Response | 7,986 | 4 | 887 |
| ✅ | `casp.003.001.01` | Sale To POI Reconciliation Request | 1,112 | 0 | 87 |
| ✅ | `casp.003.001.02` | Sale To POI Reconciliation Request | 1,449 | 0 | 130 |
| ✅ | `casp.003.001.03` | Sale To POI Reconciliation Request | 1,450 | 0 | 126 |
| ✅ | `casp.003.001.04` | Sale To POI Reconciliation Request | 1,440 | 0 | 126 |
| ✅ | `casp.003.001.05` | Sale To POI Reconciliation Request | 1,403 | 0 | 127 |
| ✅ | `casp.003.001.06` | Sale To POI Reconciliation Request | 1,590 | 0 | 149 |
| ✅ | `casp.003.001.07` | Sale To POI Reconciliation Request | 2,653 | 4 | 281 |
| ✅ | `casp.003.001.08` **latest** | Sale To POI Reconciliation Request | 2,656 | 4 | 281 |
| ✅ | `casp.004.001.01` | Sale To POI Reconciliation Response | 1,181 | 0 | 91 |
| ✅ | `casp.004.001.02` | Sale To POI Reconciliation Response | 1,518 | 0 | 134 |
| ✅ | `casp.004.001.03` | Sale To POI Reconciliation Response | 1,519 | 0 | 130 |
| ✅ | `casp.004.001.04` | Sale To POI Reconciliation Response | 1,509 | 0 | 130 |
| ✅ | `casp.004.001.05` | Sale To POI Reconciliation Response | 1,472 | 0 | 131 |
| ✅ | `casp.004.001.06` | Sale To POI Reconciliation Response | 1,659 | 0 | 153 |
| ✅ | `casp.004.001.07` | Sale To POI Reconciliation Response | 2,722 | 4 | 285 |
| ✅ | `casp.004.001.08` **latest** | Sale To POI Reconciliation Response | 2,725 | 4 | 285 |
| ✅ | `casp.005.001.01` | Sale To POI Session Management Request | 1,354 | 0 | 114 |
| ✅ | `casp.005.001.02` | Sale To POI Session Management Request | 1,972 | 0 | 196 |
| ✅ | `casp.005.001.03` | Sale To POI Session Management Request | 1,970 | 0 | 189 |
| ✅ | `casp.005.001.04` | Sale To POI Session Management Request | 1,954 | 0 | 189 |
| ✅ | `casp.005.001.05` | Sale To POI Session Management Request | 1,885 | 0 | 189 |
| ✅ | `casp.005.001.06` | Sale To POI Session Management Request | 2,239 | 0 | 233 |
| ✅ | `casp.005.001.07` | Sale To POI Session Management Request | 3,303 | 4 | 365 |
| ✅ | `casp.005.001.08` **latest** | Sale To POI Session Management Request | 3,309 | 4 | 365 |
| ✅ | `casp.006.001.01` | Sale To POI Session Management Response | 1,948 | 0 | 190 |
| ✅ | `casp.006.001.02` | Sale To POI Session Management Response | 2,743 | 0 | 294 |
| ✅ | `casp.006.001.03` | Sale To POI Session Management Response | 4,252 | 0 | 432 |
| ✅ | `casp.006.001.04` | Sale To POI Session Management Response | 4,216 | 0 | 432 |
| ✅ | `casp.006.001.05` | Sale To POI Session Management Response | 4,054 | 0 | 433 |
| ✅ | `casp.006.001.06` | Sale To POI Session Management Response | 4,929 | 0 | 543 |
| ✅ | `casp.006.001.07` | Sale To POI Session Management Response | 7,057 | 8 | 807 |
| ✅ | `casp.006.001.08` **latest** | Sale To POI Session Management Response | 7,072 | 8 | 807 |
| ✅ | `casp.007.001.01` | Sale To POI Administrative Request | 1,109 | 0 | 86 |
| ✅ | `casp.007.001.02` | Sale To POI Administrative Request | 1,446 | 0 | 129 |
| ✅ | `casp.007.001.03` | Sale To POI Administrative Request | 1,447 | 0 | 125 |
| ✅ | `casp.007.001.04` | Sale To POI Administrative Request | 1,437 | 0 | 125 |
| ✅ | `casp.007.001.05` | Sale To POI Administrative Request | 1,400 | 0 | 126 |
| ✅ | `casp.007.001.06` | Sale To POI Administrative Request | 1,587 | 0 | 148 |
| ✅ | `casp.007.001.07` | Sale To POI Administrative Request | 2,650 | 4 | 280 |
| ✅ | `casp.007.001.08` **latest** | Sale To POI Administrative Request | 2,653 | 4 | 280 |
| ✅ | `casp.008.001.01` | Sale To POI Administrative Response | 1,112 | 0 | 87 |
| ✅ | `casp.008.001.02` | Sale To POI Administrative Response | 1,449 | 0 | 130 |
| ✅ | `casp.008.001.03` | Sale To POI Administrative Response | 1,450 | 0 | 126 |
| ✅ | `casp.008.001.04` | Sale To POI Administrative Response | 1,440 | 0 | 126 |
| ✅ | `casp.008.001.05` | Sale To POI Administrative Response | 1,403 | 0 | 127 |
| ✅ | `casp.008.001.06` | Sale To POI Administrative Response | 1,590 | 0 | 149 |
| ✅ | `casp.008.001.07` | Sale To POI Administrative Response | 2,653 | 4 | 281 |
| ✅ | `casp.008.001.08` **latest** | Sale To POI Administrative Response | 2,656 | 4 | 281 |
| ✅ | `casp.009.001.01` | Sale To POI Report Request | 1,129 | 0 | 88 |
| ✅ | `casp.009.001.02` | Sale To POI Report Request | 1,466 | 0 | 131 |
| ✅ | `casp.009.001.03` | Sale To POI Report Request | 1,467 | 0 | 127 |
| ✅ | `casp.009.001.04` | Sale To POI Report Request | 1,457 | 0 | 127 |
| ✅ | `casp.009.001.05` | Sale To POI Report Request | 1,420 | 0 | 128 |
| ✅ | `casp.009.001.06` | Sale To POI Report Request | 1,607 | 0 | 150 |
| ✅ | `casp.009.001.07` | Sale To POI Report Request | 2,670 | 4 | 282 |
| ✅ | `casp.009.001.08` **latest** | Sale To POI Report Request | 2,673 | 4 | 282 |
| ✅ | `casp.010.001.01` | Sale To POI Report Response | 1,955 | 0 | 155 |
| ✅ | `casp.010.001.02` | Sale To POI Report Response | 2,707 | 0 | 265 |
| ✅ | `casp.010.001.03` | Sale To POI Report Response | 2,702 | 0 | 255 |
| ✅ | `casp.010.001.04` | Sale To POI Report Response | 2,711 | 0 | 259 |
| ✅ | `casp.010.001.05` | Sale To POI Report Response | 6,952 | 0 | 699 |
| ✅ | `casp.010.001.06` | Sale To POI Report Response | 7,847 | 0 | 805 |
| ✅ | `casp.010.001.07` | Sale To POI Report Response | 10,057 | 8 | 1,087 |
| ✅ | `casp.010.001.08` **latest** | Sale To POI Report Response | 10,535 | 8 | 1,155 |
| ✅ | `casp.011.001.01` | Sale To POI Abort | 1,220 | 0 | 103 |
| ✅ | `casp.011.001.02` | Sale To POI Abort | 1,558 | 0 | 146 |
| ✅ | `casp.011.001.03` | Sale To POI Abort | 1,558 | 0 | 141 |
| ✅ | `casp.011.001.04` | Sale To POI Abort | 1,546 | 0 | 141 |
| ✅ | `casp.011.001.05` | Sale To POI Abort | 1,501 | 0 | 141 |
| ✅ | `casp.011.001.06` | Sale To POI Abort | 1,691 | 0 | 163 |
| ✅ | `casp.011.001.07` | Sale To POI Abort | 2,754 | 4 | 295 |
| ✅ | `casp.011.001.08` **latest** | Sale To POI Abort | 2,757 | 4 | 295 |
| ✅ | `casp.012.001.01` | Sale To POI Event Notification | 1,450 | 0 | 132 |
| ✅ | `casp.012.001.02` | Sale To POI Event Notification | 1,961 | 0 | 197 |
| ✅ | `casp.012.001.03` | Sale To POI Event Notification | 1,959 | 0 | 190 |
| ✅ | `casp.012.001.04` | Sale To POI Event Notification | 1,943 | 0 | 190 |
| ✅ | `casp.012.001.05` | Sale To POI Event Notification | 1,874 | 0 | 190 |
| ✅ | `casp.012.001.06` | Sale To POI Event Notification | 2,228 | 0 | 234 |
| ✅ | `casp.012.001.07` | Sale To POI Event Notification | 3,292 | 4 | 366 |
| ✅ | `casp.012.001.08` **latest** | Sale To POI Event Notification | 3,298 | 4 | 366 |
| ✅ | `casp.013.001.01` | Sale To POI Message Rejection | 98 | 0 | 5 |
| ✅ | `casp.013.001.02` **latest** | Sale To POI Message Rejection | 98 | 0 | 5 |
| ✅ | `casp.014.001.01` | Sale To POI Message Status Request | 1,141 | 0 | 87 |
| ✅ | `casp.014.001.02` | Sale To POI Message Status Request | 1,478 | 0 | 130 |
| ✅ | `casp.014.001.03` | Sale To POI Message Status Request | 1,479 | 0 | 126 |
| ✅ | `casp.014.001.04` | Sale To POI Message Status Request | 1,469 | 0 | 126 |
| ✅ | `casp.014.001.05` | Sale To POI Message Status Request | 1,432 | 0 | 127 |
| ✅ | `casp.014.001.06` | Sale To POI Message Status Request | 1,619 | 0 | 149 |
| ✅ | `casp.014.001.07` | Sale To POI Message Status Request | 2,682 | 4 | 281 |
| ✅ | `casp.014.001.08` **latest** | Sale To POI Message Status Request | 2,685 | 4 | 281 |
| ✅ | `casp.015.001.01` | Sale To POI Message Status Response | 3,002 | 0 | 237 |
| ✅ | `casp.015.001.02` | Sale To POI Message Status Response | 4,172 | 0 | 415 |
| ✅ | `casp.015.001.03` | Sale To POI Message Status Response | 4,159 | 0 | 397 |
| ✅ | `casp.015.001.04` | Sale To POI Message Status Response | 4,226 | 0 | 409 |
| ✅ | `casp.015.001.05` | Sale To POI Message Status Response | 4,384 | 0 | 445 |
| ✅ | `casp.015.001.06` | Sale To POI Message Status Response | 4,960 | 0 | 514 |
| ✅ | `casp.015.001.07` | Sale To POI Message Status Response | 6,079 | 4 | 658 |
| ✅ | `casp.015.001.08` **latest** | Sale To POI Message Status Response | 6,436 | 4 | 709 |
| ✅ | `casp.016.001.01` | Sale To POI Device Request | 1,985 | 0 | 223 |
| ✅ | `casp.016.001.02` | Sale To POI Device Request | 2,320 | 0 | 266 |
| ✅ | `casp.016.001.03` | Sale To POI Device Request | 2,316 | 0 | 255 |
| ✅ | `casp.016.001.04` | Sale To POI Device Request | 2,291 | 0 | 255 |
| ✅ | `casp.016.001.05` | Sale To POI Device Request | 2,194 | 0 | 249 |
| ✅ | `casp.016.001.06` | Sale To POI Device Request | 2,405 | 0 | 271 |
| ✅ | `casp.016.001.07` | Sale To POI Device Request | 3,468 | 4 | 403 |
| ✅ | `casp.016.001.08` **latest** | Sale To POI Device Request | 3,471 | 4 | 403 |
| ✅ | `casp.017.001.01` | Sale To POI Device Response | 1,367 | 0 | 128 |
| ✅ | `casp.017.001.02` | Sale To POI Device Response | 1,702 | 0 | 171 |
| ✅ | `casp.017.001.03` | Sale To POI Device Response | 1,702 | 0 | 166 |
| ✅ | `casp.017.001.04` | Sale To POI Device Response | 1,689 | 0 | 166 |
| ✅ | `casp.017.001.05` | Sale To POI Device Response | 1,636 | 0 | 167 |
| ✅ | `casp.017.001.06` | Sale To POI Device Response | 1,832 | 0 | 189 |
| ✅ | `casp.017.001.07` | Sale To POI Device Response | 2,895 | 4 | 321 |
| ✅ | `casp.017.001.08` **latest** | Sale To POI Device Response | 2,898 | 4 | 321 |

[All areas](../MessageCoverage.md)
