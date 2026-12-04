# colr: Collateral Management

56 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `colr.001.001.01` | Collateral Value Query | 234 | 4 | 3 | 7 |
| ✅ | `colr.001.001.02` **latest** | Collateral Value Query | 239 | 4 | 3 | 7 |
| ✅ | `colr.002.001.01` | Collateral Value Report | 319 | 4 | 2 | 12 |
| ✅ | `colr.002.001.02` **latest** | Collateral Value Report | 325 | 5 | 3 | 12 |
| ✅ | `colr.003.001.03` | Margin Call Request | 373 | 0 | 1 | 20 |
| ✅ | `colr.003.001.04` | Margin Call Request | 665 | 0 | 1 | 63 |
| ✅ | `colr.003.001.05` **latest** | Margin Call Request | 689 | 4 | 1 | 65 |
| ✅ | `colr.004.001.03` | Margin Call Response | 358 | 0 | 1 | 21 |
| ✅ | `colr.004.001.04` | Margin Call Response | 358 | 0 | 1 | 21 |
| ✅ | `colr.004.001.05` **latest** | Margin Call Response | 370 | 2 | 1 | 22 |
| ✅ | `colr.005.001.03` | Collateral Management Cancellation Request | 135 | 0 | 1 | 2 |
| ✅ | `colr.005.001.04` | Collateral Management Cancellation Request | 135 | 0 | 1 | 2 |
| ✅ | `colr.005.001.05` | Collateral Management Cancellation Request | 174 | 0 | 1 | 4 |
| ✅ | `colr.005.001.06` **latest** | Collateral Management Cancellation Request | 195 | 2 | 1 | 6 |
| ✅ | `colr.006.001.03` | Collateral Management Cancellation Status | 110 | 1 | 1 | 3 |
| ✅ | `colr.006.001.04` | Collateral Management Cancellation Status | 110 | 1 | 1 | 3 |
| ✅ | `colr.006.001.05` **latest** | Collateral Management Cancellation Status | 122 | 3 | 1 | 4 |
| ✅ | `colr.007.001.03` | Collateral Proposal | 3,812 | 36 | 28 | 102 |
| ✅ | `colr.007.001.04` | Collateral Proposal | 3,776 | 36 | 28 | 102 |
| ✅ | `colr.007.001.05` | Collateral Proposal | 3,776 | 36 | 28 | 102 |
| ✅ | `colr.007.001.06` **latest** | Collateral Proposal | 4,112 | 146 | 28 | 103 |
| ✅ | `colr.008.001.03` | Collateral Proposal Response | 203 | 12 | 1 | 16 |
| ✅ | `colr.008.001.04` | Collateral Proposal Response | 203 | 12 | 1 | 16 |
| ✅ | `colr.008.001.05` | Collateral Proposal Response | 203 | 12 | 1 | 16 |
| ✅ | `colr.008.001.06` **latest** | Collateral Proposal Response | 215 | 14 | 1 | 17 |
| ✅ | `colr.009.001.03` | Margin Call Dispute Notification | 149 | 0 | 1 | 4 |
| ✅ | `colr.009.001.04` | Margin Call Dispute Notification | 149 | 0 | 1 | 4 |
| ✅ | `colr.009.001.05` **latest** | Margin Call Dispute Notification | 161 | 2 | 1 | 5 |
| ✅ | `colr.010.001.03` | Collateral Substitution Request | 945 | 10 | 7 | 28 |
| ✅ | `colr.010.001.04` | Collateral Substitution Request | 937 | 10 | 7 | 28 |
| ✅ | `colr.010.001.05` **latest** | Collateral Substitution Request | 1,021 | 36 | 7 | 29 |
| ✅ | `colr.011.001.03` | Collateral Substitution Response | 130 | 2 | 1 | 4 |
| ✅ | `colr.011.001.04` | Collateral Substitution Response | 130 | 2 | 1 | 4 |
| ✅ | `colr.011.001.05` **latest** | Collateral Substitution Response | 142 | 4 | 1 | 5 |
| ✅ | `colr.012.001.03` | Collateral Substitution Confirmation | 121 | 0 | 1 | 3 |
| ✅ | `colr.012.001.04` | Collateral Substitution Confirmation | 121 | 0 | 1 | 3 |
| ✅ | `colr.012.001.05` **latest** | Collateral Substitution Confirmation | 133 | 2 | 1 | 4 |
| ✅ | `colr.013.001.03` | Interest Payment Request | 234 | 2 | 1 | 9 |
| ✅ | `colr.013.001.04` | Interest Payment Request | 234 | 2 | 1 | 9 |
| ✅ | `colr.013.001.05` **latest** | Interest Payment Request | 246 | 4 | 1 | 10 |
| ✅ | `colr.014.001.03` | Interest Payment Response | 224 | 0 | 1 | 8 |
| ✅ | `colr.014.001.04` | Interest Payment Response | 224 | 0 | 1 | 8 |
| ✅ | `colr.014.001.05` **latest** | Interest Payment Response | 236 | 2 | 1 | 9 |
| ✅ | `colr.015.001.03` | Interest Payment Statement | 174 | 0 | 1 | 3 |
| ✅ | `colr.015.001.04` | Interest Payment Statement | 181 | 0 | 1 | 4 |
| ✅ | `colr.015.001.05` **latest** | Interest Payment Statement | 205 | 4 | 1 | 6 |
| ✅ | `colr.016.001.02` | Collateral And Exposure Report | 435 | 4 | 2 | 16 |
| ✅ | `colr.016.001.03` | Collateral And Exposure Report | 435 | 4 | 2 | 16 |
| ✅ | `colr.016.001.04` | Collateral And Exposure Report | 450 | 4 | 2 | 16 |
| ✅ | `colr.016.001.05` **latest** | Collateral And Exposure Report | 502 | 13 | 2 | 18 |
| ✅ | `colr.019.001.01` **latest** | Triparty Collateral Transaction Instruction | 688 | 23 | 5 | 22 |
| ✅ | `colr.020.001.01` **latest** | Triparty Collateral Transaction Instruction Processing Status Advice | 703 | 20 | 2 | 27 |
| ✅ | `colr.021.001.01` **latest** | Triparty Collateral Allegement Notification | 460 | 13 | 4 | 18 |
| ✅ | `colr.022.001.01` **latest** | Triparty Collateral And Exposure Report | 994 | 32 | 7 | 28 |
| ✅ | `colr.023.001.01` **latest** | Triparty Collateral Status Advice | 694 | 20 | 2 | 13 |
| ✅ | `colr.024.001.01` **latest** | Triparty Collateral Allegement Notification Cancellation Advice | 286 | 4 | 1 | 9 |

[All areas](../MessageCoverage.md)
