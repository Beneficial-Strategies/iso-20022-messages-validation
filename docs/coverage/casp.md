# casp: Sale to POI Card Transactions

130 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `casp.001.001.01` | Sale To POI Service Request | 4,738 | 0 | 1 | 0 |
| ✅ | `casp.001.001.02` | Sale To POI Service Request | 7,062 | 0 | 1 | 0 |
| ✅ | `casp.001.001.03` | Sale To POI Service Request | 7,065 | 0 | 1 | 0 |
| ✅ | `casp.001.001.04` | Sale To POI Service Request | 7,328 | 0 | 1 | 0 |
| ✅ | `casp.001.001.05` | Sale To POI Service Request | 7,979 | 0 | 1 | 0 |
| ✅ | `casp.001.001.06` | Sale To POI Service Request | 9,314 | 0 | 1 | 0 |
| ✅ | `casp.001.001.07` | Sale To POI Service Request | 10,642 | 4 | 8 | 0 |
| ✅ | `casp.001.001.08` **latest** | Sale To POI Service Request | 11,725 | 4 | 8 | 0 |
| ✅ | `casp.002.001.01` | Sale To POI Service Response | 4,064 | 0 | 1 | 0 |
| ✅ | `casp.002.001.02` | Sale To POI Service Response | 5,893 | 0 | 1 | 0 |
| ✅ | `casp.002.001.03` | Sale To POI Service Response | 5,850 | 0 | 1 | 0 |
| ✅ | `casp.002.001.04` | Sale To POI Service Response | 5,969 | 0 | 1 | 0 |
| ✅ | `casp.002.001.05` | Sale To POI Service Response | 6,237 | 0 | 1 | 0 |
| ✅ | `casp.002.001.06` | Sale To POI Service Response | 7,032 | 0 | 1 | 0 |
| ✅ | `casp.002.001.07` | Sale To POI Service Response | 8,326 | 4 | 8 | 0 |
| ✅ | `casp.002.001.08` **latest** | Sale To POI Service Response | 8,869 | 4 | 8 | 0 |
| ✅ | `casp.003.001.01` | Sale To POI Reconciliation Request | 1,198 | 0 | 1 | 0 |
| ✅ | `casp.003.001.02` | Sale To POI Reconciliation Request | 1,578 | 0 | 1 | 0 |
| ✅ | `casp.003.001.03` | Sale To POI Reconciliation Request | 1,575 | 0 | 1 | 0 |
| ✅ | `casp.003.001.04` | Sale To POI Reconciliation Request | 1,565 | 0 | 1 | 0 |
| ✅ | `casp.003.001.05` | Sale To POI Reconciliation Request | 1,529 | 0 | 1 | 0 |
| ✅ | `casp.003.001.06` | Sale To POI Reconciliation Request | 1,738 | 0 | 1 | 0 |
| ✅ | `casp.003.001.07` | Sale To POI Reconciliation Request | 2,930 | 4 | 8 | 0 |
| ✅ | `casp.003.001.08` **latest** | Sale To POI Reconciliation Request | 2,933 | 4 | 8 | 0 |
| ✅ | `casp.004.001.01` | Sale To POI Reconciliation Response | 1,271 | 0 | 1 | 0 |
| ✅ | `casp.004.001.02` | Sale To POI Reconciliation Response | 1,651 | 0 | 1 | 0 |
| ✅ | `casp.004.001.03` | Sale To POI Reconciliation Response | 1,648 | 0 | 1 | 0 |
| ✅ | `casp.004.001.04` | Sale To POI Reconciliation Response | 1,638 | 0 | 1 | 0 |
| ✅ | `casp.004.001.05` | Sale To POI Reconciliation Response | 1,602 | 0 | 1 | 0 |
| ✅ | `casp.004.001.06` | Sale To POI Reconciliation Response | 1,811 | 0 | 1 | 0 |
| ✅ | `casp.004.001.07` | Sale To POI Reconciliation Response | 3,003 | 4 | 8 | 0 |
| ✅ | `casp.004.001.08` **latest** | Sale To POI Reconciliation Response | 3,006 | 4 | 8 | 0 |
| ✅ | `casp.005.001.01` | Sale To POI Session Management Request | 1,467 | 0 | 1 | 0 |
| ✅ | `casp.005.001.02` | Sale To POI Session Management Request | 2,167 | 0 | 1 | 0 |
| ✅ | `casp.005.001.03` | Sale To POI Session Management Request | 2,158 | 0 | 1 | 0 |
| ✅ | `casp.005.001.04` | Sale To POI Session Management Request | 2,142 | 0 | 1 | 0 |
| ✅ | `casp.005.001.05` | Sale To POI Session Management Request | 2,073 | 0 | 1 | 0 |
| ✅ | `casp.005.001.06` | Sale To POI Session Management Request | 2,471 | 0 | 1 | 0 |
| ✅ | `casp.005.001.07` | Sale To POI Session Management Request | 3,664 | 4 | 8 | 0 |
| ✅ | `casp.005.001.08` **latest** | Sale To POI Session Management Request | 3,670 | 4 | 8 | 0 |
| ✅ | `casp.006.001.01` | Sale To POI Session Management Response | 2,137 | 0 | 1 | 0 |
| ✅ | `casp.006.001.02` | Sale To POI Session Management Response | 3,036 | 0 | 1 | 0 |
| ✅ | `casp.006.001.03` | Sale To POI Session Management Response | 4,682 | 0 | 2 | 0 |
| ✅ | `casp.006.001.04` | Sale To POI Session Management Response | 4,646 | 0 | 2 | 0 |
| ✅ | `casp.006.001.05` | Sale To POI Session Management Response | 4,485 | 0 | 2 | 0 |
| ✅ | `casp.006.001.06` | Sale To POI Session Management Response | 5,470 | 0 | 2 | 0 |
| ✅ | `casp.006.001.07` | Sale To POI Session Management Response | 7,856 | 8 | 16 | 0 |
| ✅ | `casp.006.001.08` **latest** | Sale To POI Session Management Response | 7,871 | 8 | 16 | 0 |
| ✅ | `casp.007.001.01` | Sale To POI Administrative Request | 1,194 | 0 | 1 | 0 |
| ✅ | `casp.007.001.02` | Sale To POI Administrative Request | 1,574 | 0 | 1 | 0 |
| ✅ | `casp.007.001.03` | Sale To POI Administrative Request | 1,571 | 0 | 1 | 0 |
| ✅ | `casp.007.001.04` | Sale To POI Administrative Request | 1,561 | 0 | 1 | 0 |
| ✅ | `casp.007.001.05` | Sale To POI Administrative Request | 1,525 | 0 | 1 | 0 |
| ✅ | `casp.007.001.06` | Sale To POI Administrative Request | 1,734 | 0 | 1 | 0 |
| ✅ | `casp.007.001.07` | Sale To POI Administrative Request | 2,926 | 4 | 8 | 0 |
| ✅ | `casp.007.001.08` **latest** | Sale To POI Administrative Request | 2,929 | 4 | 8 | 0 |
| ✅ | `casp.008.001.01` | Sale To POI Administrative Response | 1,198 | 0 | 1 | 0 |
| ✅ | `casp.008.001.02` | Sale To POI Administrative Response | 1,578 | 0 | 1 | 0 |
| ✅ | `casp.008.001.03` | Sale To POI Administrative Response | 1,575 | 0 | 1 | 0 |
| ✅ | `casp.008.001.04` | Sale To POI Administrative Response | 1,565 | 0 | 1 | 0 |
| ✅ | `casp.008.001.05` | Sale To POI Administrative Response | 1,529 | 0 | 1 | 0 |
| ✅ | `casp.008.001.06` | Sale To POI Administrative Response | 1,738 | 0 | 1 | 0 |
| ✅ | `casp.008.001.07` | Sale To POI Administrative Response | 2,930 | 4 | 8 | 0 |
| ✅ | `casp.008.001.08` **latest** | Sale To POI Administrative Response | 2,933 | 4 | 8 | 0 |
| ✅ | `casp.009.001.01` | Sale To POI Report Request | 1,216 | 0 | 1 | 0 |
| ✅ | `casp.009.001.02` | Sale To POI Report Request | 1,596 | 0 | 1 | 0 |
| ✅ | `casp.009.001.03` | Sale To POI Report Request | 1,593 | 0 | 1 | 0 |
| ✅ | `casp.009.001.04` | Sale To POI Report Request | 1,583 | 0 | 1 | 0 |
| ✅ | `casp.009.001.05` | Sale To POI Report Request | 1,547 | 0 | 1 | 0 |
| ✅ | `casp.009.001.06` | Sale To POI Report Request | 1,756 | 0 | 1 | 0 |
| ✅ | `casp.009.001.07` | Sale To POI Report Request | 2,948 | 4 | 8 | 0 |
| ✅ | `casp.009.001.08` **latest** | Sale To POI Report Request | 2,951 | 4 | 8 | 0 |
| ✅ | `casp.010.001.01` | Sale To POI Report Response | 2,109 | 0 | 1 | 0 |
| ✅ | `casp.010.001.02` | Sale To POI Report Response | 2,971 | 0 | 1 | 0 |
| ✅ | `casp.010.001.03` | Sale To POI Report Response | 2,956 | 0 | 1 | 0 |
| ✅ | `casp.010.001.04` | Sale To POI Report Response | 2,969 | 0 | 1 | 0 |
| ✅ | `casp.010.001.05` | Sale To POI Report Response | 7,649 | 0 | 2 | 0 |
| ✅ | `casp.010.001.06` | Sale To POI Report Response | 8,650 | 0 | 2 | 0 |
| ✅ | `casp.010.001.07` | Sale To POI Report Response | 11,136 | 8 | 16 | 0 |
| ✅ | `casp.010.001.08` **latest** | Sale To POI Report Response | 11,682 | 8 | 16 | 0 |
| ✅ | `casp.011.001.01` | Sale To POI Abort | 1,322 | 0 | 1 | 0 |
| ✅ | `casp.011.001.02` | Sale To POI Abort | 1,703 | 0 | 1 | 0 |
| ✅ | `casp.011.001.03` | Sale To POI Abort | 1,698 | 0 | 1 | 0 |
| ✅ | `casp.011.001.04` | Sale To POI Abort | 1,686 | 0 | 1 | 0 |
| ✅ | `casp.011.001.05` | Sale To POI Abort | 1,641 | 0 | 1 | 0 |
| ✅ | `casp.011.001.06` | Sale To POI Abort | 1,853 | 0 | 1 | 0 |
| ✅ | `casp.011.001.07` | Sale To POI Abort | 3,045 | 4 | 8 | 0 |
| ✅ | `casp.011.001.08` **latest** | Sale To POI Abort | 3,048 | 4 | 8 | 0 |
| ✅ | `casp.012.001.01` | Sale To POI Event Notification | 1,581 | 0 | 1 | 0 |
| ✅ | `casp.012.001.02` | Sale To POI Event Notification | 2,157 | 0 | 1 | 0 |
| ✅ | `casp.012.001.03` | Sale To POI Event Notification | 2,148 | 0 | 1 | 0 |
| ✅ | `casp.012.001.04` | Sale To POI Event Notification | 2,132 | 0 | 1 | 0 |
| ✅ | `casp.012.001.05` | Sale To POI Event Notification | 2,063 | 0 | 1 | 0 |
| ✅ | `casp.012.001.06` | Sale To POI Event Notification | 2,461 | 0 | 1 | 0 |
| ✅ | `casp.012.001.07` | Sale To POI Event Notification | 3,654 | 4 | 8 | 0 |
| ✅ | `casp.012.001.08` **latest** | Sale To POI Event Notification | 3,660 | 4 | 8 | 0 |
| ✅ | `casp.013.001.01` | Sale To POI Message Rejection | 103 | 0 | 0 | 0 |
| ✅ | `casp.013.001.02` **latest** | Sale To POI Message Rejection | 103 | 0 | 0 | 0 |
| ✅ | `casp.014.001.01` | Sale To POI Message Status Request | 1,227 | 0 | 1 | 0 |
| ✅ | `casp.014.001.02` | Sale To POI Message Status Request | 1,607 | 0 | 1 | 0 |
| ✅ | `casp.014.001.03` | Sale To POI Message Status Request | 1,604 | 0 | 1 | 0 |
| ✅ | `casp.014.001.04` | Sale To POI Message Status Request | 1,594 | 0 | 1 | 0 |
| ✅ | `casp.014.001.05` | Sale To POI Message Status Request | 1,558 | 0 | 1 | 0 |
| ✅ | `casp.014.001.06` | Sale To POI Message Status Request | 1,767 | 0 | 1 | 0 |
| ✅ | `casp.014.001.07` | Sale To POI Message Status Request | 2,959 | 4 | 8 | 0 |
| ✅ | `casp.014.001.08` **latest** | Sale To POI Message Status Request | 2,962 | 4 | 8 | 0 |
| ✅ | `casp.015.001.01` | Sale To POI Message Status Response | 3,238 | 0 | 1 | 0 |
| ✅ | `casp.015.001.02` | Sale To POI Message Status Response | 4,586 | 0 | 1 | 0 |
| ✅ | `casp.015.001.03` | Sale To POI Message Status Response | 4,555 | 0 | 1 | 0 |
| ✅ | `casp.015.001.04` | Sale To POI Message Status Response | 4,634 | 0 | 1 | 0 |
| ✅ | `casp.015.001.05` | Sale To POI Message Status Response | 4,828 | 0 | 1 | 0 |
| ✅ | `casp.015.001.06` | Sale To POI Message Status Response | 5,473 | 0 | 1 | 0 |
| ✅ | `casp.015.001.07` | Sale To POI Message Status Response | 6,733 | 4 | 8 | 0 |
| ✅ | `casp.015.001.08` **latest** | Sale To POI Message Status Response | 7,141 | 4 | 8 | 0 |
| ✅ | `casp.016.001.01` | Sale To POI Device Request | 2,207 | 0 | 1 | 0 |
| ✅ | `casp.016.001.02` | Sale To POI Device Request | 2,585 | 0 | 1 | 0 |
| ✅ | `casp.016.001.03` | Sale To POI Device Request | 2,570 | 0 | 1 | 0 |
| ✅ | `casp.016.001.04` | Sale To POI Device Request | 2,545 | 0 | 1 | 0 |
| ✅ | `casp.016.001.05` | Sale To POI Device Request | 2,442 | 0 | 1 | 0 |
| ✅ | `casp.016.001.06` | Sale To POI Device Request | 2,675 | 0 | 1 | 0 |
| ✅ | `casp.016.001.07` | Sale To POI Device Request | 3,867 | 4 | 8 | 0 |
| ✅ | `casp.016.001.08` **latest** | Sale To POI Device Request | 3,870 | 4 | 8 | 0 |
| ✅ | `casp.017.001.01` | Sale To POI Device Response | 1,494 | 0 | 1 | 0 |
| ✅ | `casp.017.001.02` | Sale To POI Device Response | 1,872 | 0 | 1 | 0 |
| ✅ | `casp.017.001.03` | Sale To POI Device Response | 1,867 | 0 | 1 | 0 |
| ✅ | `casp.017.001.04` | Sale To POI Device Response | 1,854 | 0 | 1 | 0 |
| ✅ | `casp.017.001.05` | Sale To POI Device Response | 1,802 | 0 | 1 | 0 |
| ✅ | `casp.017.001.06` | Sale To POI Device Response | 2,020 | 0 | 1 | 0 |
| ✅ | `casp.017.001.07` | Sale To POI Device Response | 3,212 | 4 | 8 | 0 |
| ✅ | `casp.017.001.08` **latest** | Sale To POI Device Response | 3,215 | 4 | 8 | 0 |

[All areas](../MessageCoverage.md)
