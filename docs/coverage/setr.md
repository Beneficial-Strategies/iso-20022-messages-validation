# setr: Securities Trade

114 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `setr.001.001.02` | Redemption Bulk Order | 1,153 | 18 | 3 | 0 |
| ✅ | `setr.001.001.03` | Redemption Bulk Order | 1,726 | 11 | 4 | 0 |
| ✅ | `setr.001.001.04` | Redemption Bulk Order | 1,927 | 19 | 4 | 0 |
| ✅ | `setr.001.001.05` **latest** | Redemption Bulk Order | 2,334 | 29 | 6 | 0 |
| ✅ | `setr.002.001.02` | Redemption Bulk Order Cancellation Instruction | 1,154 | 18 | 3 | 0 |
| ✅ | `setr.002.001.03` | Redemption Bulk Order Cancellation Request | 1,733 | 11 | 4 | 0 |
| ✅ | `setr.002.001.04` | Redemption Bulk Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.002.001.05` **latest** | Redemption Bulk Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.003.001.02` | Redemption Bulk Order Confirmation | 1,239 | 21 | 3 | 0 |
| ✅ | `setr.003.001.03` | Redemption Bulk Order Confirmation | 1,823 | 11 | 6 | 0 |
| ✅ | `setr.003.001.04` | Redemption Bulk Order Confirmation | 2,144 | 19 | 6 | 0 |
| ✅ | `setr.003.001.05` **latest** | Redemption Bulk Order Confirmation | 2,559 | 29 | 8 | 0 |
| ✅ | `setr.004.001.02` | Redemption Multiple Order | 1,151 | 18 | 4 | 0 |
| ✅ | `setr.004.001.03` | Redemption Order | 1,732 | 11 | 4 | 0 |
| ✅ | `setr.004.001.04` | Redemption Order | 1,933 | 20 | 4 | 0 |
| ✅ | `setr.004.001.05` **latest** | Redemption Order | 2,340 | 30 | 6 | 0 |
| ✅ | `setr.005.001.02` | Redemption Multiple Order Cancellation Instruction | 1,152 | 18 | 4 | 0 |
| ✅ | `setr.005.001.03` | Redemption Order Cancellation Request | 1,739 | 11 | 4 | 0 |
| ✅ | `setr.005.001.04` | Redemption Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.005.001.05` **latest** | Redemption Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.006.001.02` | Redemption Multiple Order Confirmation | 1,236 | 20 | 4 | 0 |
| ✅ | `setr.006.001.03` | Redemption Order Confirmation | 1,829 | 11 | 6 | 0 |
| ✅ | `setr.006.001.04` | Redemption Order Confirmation | 2,150 | 20 | 6 | 0 |
| ✅ | `setr.006.001.05` | Redemption Order Confirmation | 2,206 | 24 | 6 | 0 |
| ✅ | `setr.006.001.06` **latest** | Redemption Order Confirmation | 2,608 | 32 | 8 | 0 |
| ✅ | `setr.007.001.02` | Subscription Bulk Order | 1,540 | 18 | 3 | 0 |
| ✅ | `setr.007.001.03` | Subscription Bulk Order | 2,172 | 11 | 4 | 0 |
| ✅ | `setr.007.001.04` | Subscription Bulk Order | 2,405 | 19 | 4 | 0 |
| ✅ | `setr.007.001.05` **latest** | Subscription Bulk Order | 2,868 | 29 | 6 | 0 |
| ✅ | `setr.008.001.02` | Subscription Bulk Order Cancellation Instruction | 1,541 | 18 | 3 | 0 |
| ✅ | `setr.008.001.03` | Subscription Bulk Order Cancellation Request | 2,179 | 11 | 4 | 0 |
| ✅ | `setr.008.001.04` | Subscription Bulk Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.008.001.05` **latest** | Subscription Bulk Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.009.001.02` | Subscription Bulk Order Confirmation | 1,632 | 20 | 4 | 0 |
| ✅ | `setr.009.001.03` | Subscription Bulk Order Confirmation | 2,273 | 11 | 6 | 0 |
| ✅ | `setr.009.001.04` | Subscription Bulk Order Confirmation | 2,582 | 19 | 6 | 0 |
| ✅ | `setr.009.001.05` **latest** | Subscription Bulk Order Confirmation | 3,050 | 29 | 8 | 0 |
| ✅ | `setr.010.001.02` | Subscription Multiple Order | 1,540 | 18 | 4 | 0 |
| ✅ | `setr.010.001.03` | Subscription Order | 2,177 | 11 | 4 | 0 |
| ✅ | `setr.010.001.04` | Subscription Order | 2,411 | 20 | 4 | 0 |
| ✅ | `setr.010.001.05` **latest** | Subscription Order | 2,873 | 30 | 6 | 0 |
| ✅ | `setr.011.001.02` | Subscription Multiple Order Cancellation Instruction | 1,541 | 18 | 4 | 0 |
| ✅ | `setr.011.001.03` | Subscription Order Cancellation Request | 2,184 | 11 | 4 | 0 |
| ✅ | `setr.011.001.04` | Subscription Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.011.001.05` **latest** | Subscription Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.012.001.02` | Subscription Multiple Order Confirmation | 1,632 | 20 | 4 | 0 |
| ✅ | `setr.012.001.03` | Subscription Order Confirmation | 2,279 | 11 | 6 | 0 |
| ✅ | `setr.012.001.04` | Subscription Order Confirmation | 2,586 | 19 | 7 | 0 |
| ✅ | `setr.012.001.05` | Subscription Order Confirmation | 2,617 | 24 | 7 | 0 |
| ✅ | `setr.012.001.06` **latest** | Subscription Order Confirmation | 3,068 | 32 | 9 | 0 |
| ✅ | `setr.013.001.02` | Switch Order | 1,697 | 28 | 4 | 0 |
| ✅ | `setr.013.001.03` | Switch Order | 2,343 | 12 | 9 | 0 |
| ✅ | `setr.013.001.04` | Switch Order | 2,695 | 28 | 8 | 0 |
| ✅ | `setr.013.001.05` **latest** | Switch Order | 3,294 | 46 | 12 | 0 |
| ✅ | `setr.014.001.02` | Switch Order Cancellation Instruction | 1,698 | 28 | 5 | 0 |
| ✅ | `setr.014.001.03` | Switch Order Cancellation Request | 2,346 | 12 | 10 | 0 |
| ✅ | `setr.014.001.04` | Switch Order Cancellation Request | 70 | 0 | 1 | 0 |
| ✅ | `setr.014.001.05` **latest** | Switch Order Cancellation Request | 71 | 0 | 1 | 0 |
| ✅ | `setr.015.001.02` | Switch Order Confirmation | 1,824 | 30 | 4 | 0 |
| ✅ | `setr.015.001.03` | Switch Order Confirmation | 2,451 | 9 | 9 | 0 |
| ✅ | `setr.015.001.04` | Switch Order Confirmation | 3,036 | 25 | 10 | 0 |
| ✅ | `setr.015.001.05` **latest** | Switch Order Confirmation | 3,652 | 43 | 14 | 0 |
| ✅ | `setr.016.001.02` | Order Instruction Status Report | 333 | 9 | 3 | 0 |
| ✅ | `setr.016.001.03` | Order Instruction Status Report | 610 | 4 | 5 | 0 |
| ✅ | `setr.016.001.04` | Order Instruction Status Report | 674 | 9 | 7 | 0 |
| ✅ | `setr.016.001.05` **latest** | Order Instruction Status Report | 729 | 18 | 7 | 0 |
| ✅ | `setr.017.001.02` | Order Cancellation Status Report | 81 | 1 | 1 | 0 |
| ✅ | `setr.017.001.03` | Order Cancellation Status Report | 211 | 0 | 4 | 0 |
| ✅ | `setr.017.001.04` | Order Cancellation Status Report | 236 | 1 | 5 | 0 |
| ✅ | `setr.017.001.05` **latest** | Order Cancellation Status Report | 256 | 3 | 5 | 0 |
| ✅ | `setr.018.001.02` | Request For Order Status Report | 92 | 0 | 2 | 0 |
| ✅ | `setr.018.001.03` | Request For Order Status Report | 168 | 0 | 4 | 0 |
| ✅ | `setr.018.001.04` | Request For Order Status Report | 194 | 2 | 5 | 0 |
| ✅ | `setr.018.001.05` **latest** | Request For Order Status Report | 208 | 2 | 5 | 0 |
| ✅ | `setr.027.001.01` | Securities Trade Confirmation | 4,822 | 48 | 69 | 0 |
| ✅ | `setr.027.001.02` | Securities Trade Confirmation | 4,879 | 49 | 69 | 0 |
| ✅ | `setr.027.001.03` | Securities Trade Confirmation | 4,882 | 52 | 66 | 0 |
| ✅ | `setr.027.001.04` | Securities Trade Confirmation | 4,882 | 52 | 66 | 0 |
| ✅ | `setr.027.001.05` **latest** | Securities Trade Confirmation | 4,884 | 52 | 66 | 0 |
| ✅ | `setr.029.001.01` | Securities Trade Confirmation Cancellation | 245 | 1 | 8 | 0 |
| ✅ | `setr.029.001.02` **latest** | Securities Trade Confirmation Cancellation | 245 | 1 | 8 | 0 |
| ✅ | `setr.030.001.01` | Securities Trade Confirmation Response | 454 | 2 | 8 | 0 |
| ✅ | `setr.030.001.02` | Securities Trade Confirmation Response | 454 | 2 | 8 | 0 |
| ✅ | `setr.030.001.03` **latest** | Securities Trade Confirmation Response | 456 | 2 | 8 | 0 |
| ✅ | `setr.044.001.01` | Securities Trade Confirmation Status Advice | 2,461 | 27 | 88 | 0 |
| ✅ | `setr.044.001.02` | Securities Trade Confirmation Status Advice | 2,465 | 31 | 84 | 0 |
| ✅ | `setr.044.001.03` | Securities Trade Confirmation Status Advice | 2,465 | 31 | 44 | 0 |
| ✅ | `setr.044.001.04` **latest** | Securities Trade Confirmation Status Advice | 2,467 | 31 | 44 | 0 |
| ✅ | `setr.047.001.01` | Subscription Order Confirmation Cancellation Instruction | 2,290 | 12 | 6 | 0 |
| ✅ | `setr.047.001.02` | Subscription Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 0 |
| ✅ | `setr.047.001.03` **latest** | Subscription Order Confirmation Cancellation Instruction | 98 | 0 | 0 | 0 |
| ✅ | `setr.048.001.01` **latest** | Subscription Order Confirmation Amendment | 2,279 | 11 | 6 | 0 |
| ✅ | `setr.049.001.01` | Subscription Bulk Order Confirmation Cancellation Instruction | 2,283 | 12 | 6 | 0 |
| ✅ | `setr.049.001.02` | Subscription Bulk Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 0 |
| ✅ | `setr.049.001.03` **latest** | Subscription Bulk Order Confirmation Cancellation Instruction | 98 | 0 | 0 | 0 |
| ✅ | `setr.050.001.01` **latest** | Subscription Bulk Order Confirmation Amendment | 2,273 | 11 | 6 | 0 |
| ✅ | `setr.051.001.01` | Redemption Order Confirmation Cancellation Instruction | 1,839 | 12 | 6 | 0 |
| ✅ | `setr.051.001.02` | Redemption Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 0 |
| ✅ | `setr.051.001.03` **latest** | Redemption Order Confirmation Cancellation Instruction | 98 | 0 | 0 | 0 |
| ✅ | `setr.052.001.01` **latest** | Redemption Order Confirmation Amendment | 1,829 | 11 | 6 | 0 |
| ✅ | `setr.053.001.01` | Redemption Bulk Order Confirmation Cancellation Instruction | 1,833 | 12 | 6 | 0 |
| ✅ | `setr.053.001.02` | Redemption Bulk Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 0 |
| ✅ | `setr.053.001.03` **latest** | Redemption Bulk Order Confirmation Cancellation Instruction | 98 | 0 | 0 | 0 |
| ✅ | `setr.054.001.01` **latest** | Redemption Bulk Order Confirmation Amendment | 1,823 | 11 | 6 | 0 |
| ✅ | `setr.055.001.01` | Switch Order Confirmation Cancellation Instruction | 2,461 | 10 | 9 | 0 |
| ✅ | `setr.055.001.02` | Switch Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 0 |
| ✅ | `setr.055.001.03` **latest** | Switch Order Confirmation Cancellation Instruction | 98 | 0 | 0 | 0 |
| ✅ | `setr.056.001.01` **latest** | Switch Order Confirmation Amendment | 2,451 | 9 | 9 | 0 |
| ✅ | `setr.057.001.01` | Order Confirmation Status Report | 190 | 0 | 4 | 0 |
| ✅ | `setr.057.001.02` | Order Confirmation Status Report | 209 | 1 | 5 | 0 |
| ✅ | `setr.057.001.03` **latest** | Order Confirmation Status Report | 221 | 1 | 5 | 0 |
| ✅ | `setr.058.001.01` | Request For Order Confirmation Status Report | 167 | 0 | 4 | 0 |
| ✅ | `setr.058.001.02` | Request For Order Confirmation Status Report | 194 | 2 | 5 | 0 |
| ✅ | `setr.058.001.03` **latest** | Request For Order Confirmation Status Report | 208 | 2 | 5 | 0 |

[All areas](../MessageCoverage.md)
