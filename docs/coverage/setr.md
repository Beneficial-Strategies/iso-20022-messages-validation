# setr: Securities Trade

114 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `setr.001.001.02` | Redemption Bulk Order | 1,139 | 18 | 3 | 14 |
| ✅ | `setr.001.001.03` | Redemption Bulk Order | 1,719 | 11 | 4 | 7 |
| ✅ | `setr.001.001.04` | Redemption Bulk Order | 1,891 | 17 | 6 | 34 |
| ✅ | `setr.001.001.05` **latest** | Redemption Bulk Order | 2,296 | 27 | 8 | 36 |
| ✅ | `setr.002.001.02` | Redemption Bulk Order Cancellation Instruction | 1,140 | 18 | 3 | 14 |
| ✅ | `setr.002.001.03` | Redemption Bulk Order Cancellation Request | 1,726 | 11 | 4 | 7 |
| ✅ | `setr.002.001.04` | Redemption Bulk Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.002.001.05` **latest** | Redemption Bulk Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.003.001.02` | Redemption Bulk Order Confirmation | 1,221 | 21 | 3 | 18 |
| ✅ | `setr.003.001.03` | Redemption Bulk Order Confirmation | 1,814 | 11 | 6 | 9 |
| ✅ | `setr.003.001.04` | Redemption Bulk Order Confirmation | 2,101 | 19 | 6 | 43 |
| ✅ | `setr.003.001.05` **latest** | Redemption Bulk Order Confirmation | 2,514 | 29 | 8 | 45 |
| ✅ | `setr.004.001.02` | Redemption Multiple Order | 1,137 | 18 | 4 | 14 |
| ✅ | `setr.004.001.03` | Redemption Order | 1,725 | 11 | 4 | 7 |
| ✅ | `setr.004.001.04` | Redemption Order | 1,897 | 18 | 6 | 34 |
| ✅ | `setr.004.001.05` **latest** | Redemption Order | 2,302 | 28 | 8 | 36 |
| ✅ | `setr.005.001.02` | Redemption Multiple Order Cancellation Instruction | 1,138 | 18 | 4 | 14 |
| ✅ | `setr.005.001.03` | Redemption Order Cancellation Request | 1,732 | 11 | 4 | 7 |
| ✅ | `setr.005.001.04` | Redemption Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.005.001.05` **latest** | Redemption Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.006.001.02` | Redemption Multiple Order Confirmation | 1,218 | 20 | 4 | 18 |
| ✅ | `setr.006.001.03` | Redemption Order Confirmation | 1,820 | 11 | 6 | 9 |
| ✅ | `setr.006.001.04` | Redemption Order Confirmation | 2,107 | 20 | 6 | 43 |
| ✅ | `setr.006.001.05` | Redemption Order Confirmation | 2,162 | 24 | 6 | 44 |
| ✅ | `setr.006.001.06` **latest** | Redemption Order Confirmation | 2,562 | 32 | 8 | 46 |
| ✅ | `setr.007.001.02` | Subscription Bulk Order | 1,524 | 18 | 3 | 16 |
| ✅ | `setr.007.001.03` | Subscription Bulk Order | 2,163 | 11 | 4 | 9 |
| ✅ | `setr.007.001.04` | Subscription Bulk Order | 2,364 | 17 | 6 | 39 |
| ✅ | `setr.007.001.05` **latest** | Subscription Bulk Order | 2,825 | 27 | 8 | 41 |
| ✅ | `setr.008.001.02` | Subscription Bulk Order Cancellation Instruction | 1,525 | 18 | 3 | 16 |
| ✅ | `setr.008.001.03` | Subscription Bulk Order Cancellation Request | 2,170 | 11 | 4 | 9 |
| ✅ | `setr.008.001.04` | Subscription Bulk Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.008.001.05` **latest** | Subscription Bulk Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.009.001.02` | Subscription Bulk Order Confirmation | 1,612 | 20 | 4 | 20 |
| ✅ | `setr.009.001.03` | Subscription Bulk Order Confirmation | 2,262 | 11 | 6 | 11 |
| ✅ | `setr.009.001.04` | Subscription Bulk Order Confirmation | 2,535 | 19 | 6 | 47 |
| ✅ | `setr.009.001.05` **latest** | Subscription Bulk Order Confirmation | 3,001 | 29 | 8 | 49 |
| ✅ | `setr.010.001.02` | Subscription Multiple Order | 1,524 | 18 | 4 | 16 |
| ✅ | `setr.010.001.03` | Subscription Order | 2,168 | 11 | 4 | 9 |
| ✅ | `setr.010.001.04` | Subscription Order | 2,370 | 18 | 6 | 39 |
| ✅ | `setr.010.001.05` **latest** | Subscription Order | 2,830 | 28 | 8 | 41 |
| ✅ | `setr.011.001.02` | Subscription Multiple Order Cancellation Instruction | 1,525 | 18 | 4 | 16 |
| ✅ | `setr.011.001.03` | Subscription Order Cancellation Request | 2,175 | 11 | 4 | 9 |
| ✅ | `setr.011.001.04` | Subscription Order Cancellation Request | 70 | 0 | 0 | 0 |
| ✅ | `setr.011.001.05` **latest** | Subscription Order Cancellation Request | 71 | 0 | 0 | 0 |
| ✅ | `setr.012.001.02` | Subscription Multiple Order Confirmation | 1,612 | 20 | 4 | 20 |
| ✅ | `setr.012.001.03` | Subscription Order Confirmation | 2,268 | 11 | 6 | 11 |
| ✅ | `setr.012.001.04` | Subscription Order Confirmation | 2,539 | 19 | 7 | 47 |
| ✅ | `setr.012.001.05` | Subscription Order Confirmation | 2,570 | 24 | 7 | 47 |
| ✅ | `setr.012.001.06` **latest** | Subscription Order Confirmation | 3,019 | 32 | 9 | 49 |
| ✅ | `setr.013.001.02` | Switch Order | 1,677 | 28 | 4 | 20 |
| ✅ | `setr.013.001.03` | Switch Order | 2,336 | 12 | 9 | 7 |
| ✅ | `setr.013.001.04` | Switch Order | 2,649 | 24 | 12 | 42 |
| ✅ | `setr.013.001.05` **latest** | Switch Order | 3,244 | 42 | 16 | 46 |
| ✅ | `setr.014.001.02` | Switch Order Cancellation Instruction | 1,678 | 28 | 5 | 20 |
| ✅ | `setr.014.001.03` | Switch Order Cancellation Request | 2,339 | 12 | 10 | 7 |
| ✅ | `setr.014.001.04` | Switch Order Cancellation Request | 70 | 0 | 1 | 0 |
| ✅ | `setr.014.001.05` **latest** | Switch Order Cancellation Request | 71 | 0 | 1 | 0 |
| ✅ | `setr.015.001.02` | Switch Order Confirmation | 1,797 | 30 | 4 | 27 |
| ✅ | `setr.015.001.03` | Switch Order Confirmation | 2,442 | 9 | 9 | 9 |
| ✅ | `setr.015.001.04` | Switch Order Confirmation | 2,977 | 25 | 10 | 59 |
| ✅ | `setr.015.001.05` **latest** | Switch Order Confirmation | 3,589 | 43 | 14 | 63 |
| ✅ | `setr.016.001.02` | Order Instruction Status Report | 320 | 9 | 3 | 13 |
| ✅ | `setr.016.001.03` | Order Instruction Status Report | 577 | 4 | 5 | 33 |
| ✅ | `setr.016.001.04` | Order Instruction Status Report | 640 | 9 | 7 | 34 |
| ✅ | `setr.016.001.05` **latest** | Order Instruction Status Report | 695 | 18 | 7 | 34 |
| ✅ | `setr.017.001.02` | Order Cancellation Status Report | 79 | 1 | 1 | 2 |
| ✅ | `setr.017.001.03` | Order Cancellation Status Report | 207 | 0 | 4 | 4 |
| ✅ | `setr.017.001.04` | Order Cancellation Status Report | 232 | 1 | 5 | 4 |
| ✅ | `setr.017.001.05` **latest** | Order Cancellation Status Report | 252 | 3 | 5 | 4 |
| ✅ | `setr.018.001.02` | Request For Order Status Report | 92 | 0 | 2 | 0 |
| ✅ | `setr.018.001.03` | Request For Order Status Report | 168 | 0 | 4 | 0 |
| ✅ | `setr.018.001.04` | Request For Order Status Report | 194 | 2 | 5 | 0 |
| ✅ | `setr.018.001.05` **latest** | Request For Order Status Report | 208 | 2 | 5 | 0 |
| ✅ | `setr.027.001.01` | Securities Trade Confirmation | 4,701 | 48 | 69 | 121 |
| ✅ | `setr.027.001.02` | Securities Trade Confirmation | 4,757 | 49 | 69 | 122 |
| ✅ | `setr.027.001.03` | Securities Trade Confirmation | 4,760 | 52 | 66 | 122 |
| ✅ | `setr.027.001.04` | Securities Trade Confirmation | 4,760 | 52 | 66 | 122 |
| ✅ | `setr.027.001.05` **latest** | Securities Trade Confirmation | 4,762 | 52 | 66 | 122 |
| ✅ | `setr.029.001.01` | Securities Trade Confirmation Cancellation | 240 | 1 | 8 | 5 |
| ✅ | `setr.029.001.02` **latest** | Securities Trade Confirmation Cancellation | 240 | 1 | 8 | 5 |
| ✅ | `setr.030.001.01` | Securities Trade Confirmation Response | 433 | 2 | 8 | 21 |
| ✅ | `setr.030.001.02` | Securities Trade Confirmation Response | 433 | 2 | 8 | 21 |
| ✅ | `setr.030.001.03` **latest** | Securities Trade Confirmation Response | 435 | 2 | 8 | 21 |
| ✅ | `setr.044.001.01` | Securities Trade Confirmation Status Advice | 2,366 | 27 | 88 | 95 |
| ✅ | `setr.044.001.02` | Securities Trade Confirmation Status Advice | 2,370 | 31 | 84 | 95 |
| ✅ | `setr.044.001.03` | Securities Trade Confirmation Status Advice | 2,370 | 31 | 44 | 95 |
| ✅ | `setr.044.001.04` **latest** | Securities Trade Confirmation Status Advice | 2,372 | 31 | 44 | 95 |
| ✅ | `setr.047.001.01` | Subscription Order Confirmation Cancellation Instruction | 2,279 | 12 | 6 | 11 |
| ✅ | `setr.047.001.02` | Subscription Order Confirmation Cancellation Instruction | 96 | 0 | 0 | 1 |
| ✅ | `setr.047.001.03` **latest** | Subscription Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 1 |
| ✅ | `setr.048.001.01` **latest** | Subscription Order Confirmation Amendment | 2,268 | 11 | 6 | 11 |
| ✅ | `setr.049.001.01` | Subscription Bulk Order Confirmation Cancellation Instruction | 2,272 | 12 | 6 | 11 |
| ✅ | `setr.049.001.02` | Subscription Bulk Order Confirmation Cancellation Instruction | 96 | 0 | 0 | 1 |
| ✅ | `setr.049.001.03` **latest** | Subscription Bulk Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 1 |
| ✅ | `setr.050.001.01` **latest** | Subscription Bulk Order Confirmation Amendment | 2,262 | 11 | 6 | 11 |
| ✅ | `setr.051.001.01` | Redemption Order Confirmation Cancellation Instruction | 1,830 | 12 | 6 | 9 |
| ✅ | `setr.051.001.02` | Redemption Order Confirmation Cancellation Instruction | 96 | 0 | 0 | 1 |
| ✅ | `setr.051.001.03` **latest** | Redemption Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 1 |
| ✅ | `setr.052.001.01` **latest** | Redemption Order Confirmation Amendment | 1,820 | 11 | 6 | 9 |
| ✅ | `setr.053.001.01` | Redemption Bulk Order Confirmation Cancellation Instruction | 1,824 | 12 | 6 | 9 |
| ✅ | `setr.053.001.02` | Redemption Bulk Order Confirmation Cancellation Instruction | 96 | 0 | 0 | 1 |
| ✅ | `setr.053.001.03` **latest** | Redemption Bulk Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 1 |
| ✅ | `setr.054.001.01` **latest** | Redemption Bulk Order Confirmation Amendment | 1,814 | 11 | 6 | 9 |
| ✅ | `setr.055.001.01` | Switch Order Confirmation Cancellation Instruction | 2,452 | 10 | 9 | 9 |
| ✅ | `setr.055.001.02` | Switch Order Confirmation Cancellation Instruction | 96 | 0 | 0 | 1 |
| ✅ | `setr.055.001.03` **latest** | Switch Order Confirmation Cancellation Instruction | 97 | 0 | 0 | 1 |
| ✅ | `setr.056.001.01` **latest** | Switch Order Confirmation Amendment | 2,442 | 9 | 9 | 9 |
| ✅ | `setr.057.001.01` | Order Confirmation Status Report | 187 | 0 | 4 | 3 |
| ✅ | `setr.057.001.02` | Order Confirmation Status Report | 206 | 1 | 5 | 3 |
| ✅ | `setr.057.001.03` **latest** | Order Confirmation Status Report | 218 | 1 | 5 | 3 |
| ✅ | `setr.058.001.01` | Request For Order Confirmation Status Report | 167 | 0 | 4 | 0 |
| ✅ | `setr.058.001.02` | Request For Order Confirmation Status Report | 194 | 2 | 5 | 0 |
| ✅ | `setr.058.001.03` **latest** | Request For Order Confirmation Status Report | 208 | 2 | 5 | 0 |

[All areas](../MessageCoverage.md)
