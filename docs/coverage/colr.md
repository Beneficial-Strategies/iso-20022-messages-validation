# colr: Collateral Management

56 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `colr.001.001.01` | Collateral Value Query | 241 | 4 | 3 | 0 |
| ✅ | `colr.001.001.02` **latest** | Collateral Value Query | 246 | 4 | 3 | 0 |
| ✅ | `colr.002.001.01` | Collateral Value Report | 331 | 4 | 2 | 0 |
| ✅ | `colr.002.001.02` **latest** | Collateral Value Report | 337 | 5 | 3 | 0 |
| ✅ | `colr.003.001.03` | Margin Call Request | 393 | 0 | 1 | 0 |
| ✅ | `colr.003.001.04` | Margin Call Request | 728 | 0 | 1 | 0 |
| ✅ | `colr.003.001.05` **latest** | Margin Call Request | 754 | 4 | 1 | 0 |
| ✅ | `colr.004.001.03` | Margin Call Response | 379 | 0 | 1 | 0 |
| ✅ | `colr.004.001.04` | Margin Call Response | 379 | 0 | 1 | 0 |
| ✅ | `colr.004.001.05` **latest** | Margin Call Response | 392 | 2 | 1 | 0 |
| ✅ | `colr.005.001.03` | Collateral Management Cancellation Request | 137 | 0 | 1 | 0 |
| ✅ | `colr.005.001.04` | Collateral Management Cancellation Request | 137 | 0 | 1 | 0 |
| ✅ | `colr.005.001.05` | Collateral Management Cancellation Request | 178 | 0 | 1 | 0 |
| ✅ | `colr.005.001.06` **latest** | Collateral Management Cancellation Request | 201 | 2 | 1 | 0 |
| ✅ | `colr.006.001.03` | Collateral Management Cancellation Status | 113 | 1 | 1 | 0 |
| ✅ | `colr.006.001.04` | Collateral Management Cancellation Status | 113 | 1 | 1 | 0 |
| ✅ | `colr.006.001.05` **latest** | Collateral Management Cancellation Status | 126 | 3 | 1 | 0 |
| ✅ | `colr.007.001.03` | Collateral Proposal | 3,914 | 36 | 28 | 0 |
| ✅ | `colr.007.001.04` | Collateral Proposal | 3,878 | 36 | 28 | 0 |
| ✅ | `colr.007.001.05` | Collateral Proposal | 3,878 | 36 | 28 | 0 |
| ✅ | `colr.007.001.06` **latest** | Collateral Proposal | 4,215 | 146 | 28 | 0 |
| ✅ | `colr.008.001.03` | Collateral Proposal Response | 219 | 12 | 1 | 0 |
| ✅ | `colr.008.001.04` | Collateral Proposal Response | 219 | 12 | 1 | 0 |
| ✅ | `colr.008.001.05` | Collateral Proposal Response | 219 | 12 | 1 | 0 |
| ✅ | `colr.008.001.06` **latest** | Collateral Proposal Response | 232 | 14 | 1 | 0 |
| ✅ | `colr.009.001.03` | Margin Call Dispute Notification | 153 | 0 | 1 | 0 |
| ✅ | `colr.009.001.04` | Margin Call Dispute Notification | 153 | 0 | 1 | 0 |
| ✅ | `colr.009.001.05` **latest** | Margin Call Dispute Notification | 166 | 2 | 1 | 0 |
| ✅ | `colr.010.001.03` | Collateral Substitution Request | 973 | 10 | 7 | 0 |
| ✅ | `colr.010.001.04` | Collateral Substitution Request | 965 | 10 | 7 | 0 |
| ✅ | `colr.010.001.05` **latest** | Collateral Substitution Request | 1,050 | 36 | 7 | 0 |
| ✅ | `colr.011.001.03` | Collateral Substitution Response | 134 | 2 | 1 | 0 |
| ✅ | `colr.011.001.04` | Collateral Substitution Response | 134 | 2 | 1 | 0 |
| ✅ | `colr.011.001.05` **latest** | Collateral Substitution Response | 147 | 4 | 1 | 0 |
| ✅ | `colr.012.001.03` | Collateral Substitution Confirmation | 124 | 0 | 1 | 0 |
| ✅ | `colr.012.001.04` | Collateral Substitution Confirmation | 124 | 0 | 1 | 0 |
| ✅ | `colr.012.001.05` **latest** | Collateral Substitution Confirmation | 137 | 2 | 1 | 0 |
| ✅ | `colr.013.001.03` | Interest Payment Request | 243 | 2 | 1 | 0 |
| ✅ | `colr.013.001.04` | Interest Payment Request | 243 | 2 | 1 | 0 |
| ✅ | `colr.013.001.05` **latest** | Interest Payment Request | 256 | 4 | 1 | 0 |
| ✅ | `colr.014.001.03` | Interest Payment Response | 232 | 0 | 1 | 0 |
| ✅ | `colr.014.001.04` | Interest Payment Response | 232 | 0 | 1 | 0 |
| ✅ | `colr.014.001.05` **latest** | Interest Payment Response | 245 | 2 | 1 | 0 |
| ✅ | `colr.015.001.03` | Interest Payment Statement | 177 | 0 | 1 | 0 |
| ✅ | `colr.015.001.04` | Interest Payment Statement | 185 | 0 | 1 | 0 |
| ✅ | `colr.015.001.05` **latest** | Interest Payment Statement | 211 | 4 | 1 | 0 |
| ✅ | `colr.016.001.02` | Collateral And Exposure Report | 451 | 4 | 2 | 0 |
| ✅ | `colr.016.001.03` | Collateral And Exposure Report | 451 | 4 | 2 | 0 |
| ✅ | `colr.016.001.04` | Collateral And Exposure Report | 466 | 4 | 2 | 0 |
| ✅ | `colr.016.001.05` **latest** | Collateral And Exposure Report | 520 | 13 | 2 | 0 |
| ✅ | `colr.019.001.01` **latest** | Triparty Collateral Transaction Instruction | 710 | 23 | 5 | 0 |
| ✅ | `colr.020.001.01` **latest** | Triparty Collateral Transaction Instruction Processing Status Advice | 730 | 20 | 2 | 0 |
| ✅ | `colr.021.001.01` **latest** | Triparty Collateral Allegement Notification | 478 | 13 | 4 | 0 |
| ✅ | `colr.022.001.01` **latest** | Triparty Collateral And Exposure Report | 1,022 | 32 | 7 | 0 |
| ✅ | `colr.023.001.01` **latest** | Triparty Collateral Status Advice | 707 | 20 | 2 | 0 |
| ✅ | `colr.024.001.01` **latest** | Triparty Collateral Allegement Notification Cancellation Advice | 295 | 4 | 1 | 0 |

[All areas](../MessageCoverage.md)
