# tsmt: Trade Services Management

69 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `tsmt.001.001.03` **latest** | Acknowledgement | 25 | 0 | 0 | 2 |
| ✅ | `tsmt.002.001.03` | Activity Report | 32 | 0 | 0 | 1 |
| ✅ | `tsmt.002.001.04` **latest** | Activity Report | 32 | 0 | 0 | 1 |
| ✅ | `tsmt.003.001.03` **latest** | Activity Report Request | 11 | 0 | 0 | 0 |
| ✅ | `tsmt.004.001.02` **latest** | Activity Report Set Up Request | 10 | 0 | 0 | 0 |
| ✅ | `tsmt.005.001.02` **latest** | Amendment Acceptance | 18 | 0 | 0 | 0 |
| ✅ | `tsmt.006.001.03` **latest** | Amendment Acceptance Notification | 34 | 0 | 0 | 2 |
| ✅ | `tsmt.007.001.02` **latest** | Amendment Rejection | 26 | 0 | 0 | 0 |
| ✅ | `tsmt.008.001.03` **latest** | Amendment Rejection Notification | 42 | 0 | 0 | 2 |
| ✅ | `tsmt.009.001.03` | Baseline Amendment Request | 511 | 3 | 2 | 24 |
| ✅ | `tsmt.009.001.04` | Baseline Amendment Request | 617 | 3 | 2 | 28 |
| ✅ | `tsmt.009.001.05` **latest** | Baseline Amendment Request | 620 | 3 | 3 | 27 |
| ✅ | `tsmt.010.001.03` **latest** | Baseline Match Report | 88 | 0 | 0 | 2 |
| ✅ | `tsmt.011.001.03` | Baseline Report | 165 | 0 | 0 | 10 |
| ✅ | `tsmt.011.001.04` **latest** | Baseline Report | 173 | 0 | 0 | 10 |
| ✅ | `tsmt.012.001.03` | Baseline Re Submission | 513 | 3 | 2 | 24 |
| ✅ | `tsmt.012.001.04` | Baseline Re Submission | 619 | 3 | 2 | 28 |
| ✅ | `tsmt.012.001.05` **latest** | Baseline Re Submission | 622 | 3 | 3 | 27 |
| ✅ | `tsmt.013.001.03` **latest** | Data Set Match Report | 86 | 0 | 0 | 4 |
| ✅ | `tsmt.014.001.03` | Data Set Submission | 665 | 2 | 0 | 29 |
| ✅ | `tsmt.014.001.04` | Data Set Submission | 729 | 2 | 0 | 30 |
| ✅ | `tsmt.014.001.05` **latest** | Data Set Submission | 730 | 2 | 3 | 29 |
| ✅ | `tsmt.015.001.03` **latest** | Delta Report | 84 | 0 | 0 | 2 |
| ✅ | `tsmt.016.001.03` **latest** | Error Report | 38 | 0 | 0 | 2 |
| ✅ | `tsmt.017.001.03` | Forward Data Set Submission Report | 679 | 2 | 0 | 30 |
| ✅ | `tsmt.017.001.04` | Forward Data Set Submission Report | 743 | 2 | 0 | 31 |
| ✅ | `tsmt.017.001.05` **latest** | Forward Data Set Submission Report | 744 | 2 | 3 | 30 |
| ✅ | `tsmt.018.001.03` | Full Push Through Report | 525 | 3 | 2 | 27 |
| ✅ | `tsmt.018.001.04` | Full Push Through Report | 631 | 3 | 2 | 31 |
| ✅ | `tsmt.018.001.05` **latest** | Full Push Through Report | 634 | 3 | 3 | 30 |
| ✅ | `tsmt.019.001.03` | Initial Baseline Submission | 513 | 3 | 2 | 25 |
| ✅ | `tsmt.019.001.04` | Initial Baseline Submission | 619 | 3 | 2 | 29 |
| ✅ | `tsmt.019.001.05` **latest** | Initial Baseline Submission | 622 | 3 | 3 | 28 |
| ✅ | `tsmt.020.001.02` **latest** | Mis Match Acceptance | 15 | 0 | 0 | 0 |
| ✅ | `tsmt.021.001.03` **latest** | Mis Match Acceptance Notification | 28 | 0 | 0 | 2 |
| ✅ | `tsmt.022.001.02` **latest** | Mis Match Rejection | 23 | 0 | 0 | 0 |
| ✅ | `tsmt.023.001.03` **latest** | Mis Match Rejection Notification | 36 | 0 | 0 | 2 |
| ✅ | `tsmt.024.001.03` **latest** | Action Reminder | 28 | 0 | 0 | 2 |
| ✅ | `tsmt.025.001.03` **latest** | Status Change Notification | 22 | 0 | 0 | 2 |
| ✅ | `tsmt.026.001.02` **latest** | Status Change Request | 14 | 0 | 0 | 1 |
| ✅ | `tsmt.027.001.02` **latest** | Status Change Request Acceptance | 12 | 0 | 0 | 1 |
| ✅ | `tsmt.028.001.03` **latest** | Status Change Request Notification | 29 | 0 | 0 | 3 |
| ✅ | `tsmt.029.001.02` **latest** | Status Change Request Rejection | 15 | 0 | 0 | 1 |
| ✅ | `tsmt.030.001.03` **latest** | Status Change Request Rejection Notification | 27 | 0 | 0 | 3 |
| ✅ | `tsmt.031.001.03` **latest** | Status Extension Request Acceptance | 12 | 0 | 0 | 1 |
| ✅ | `tsmt.032.001.03` **latest** | Status Extension Notification | 25 | 0 | 0 | 2 |
| ✅ | `tsmt.033.001.03` **latest** | Status Extension Request Rejection | 15 | 0 | 0 | 1 |
| ✅ | `tsmt.034.001.03` **latest** | Status Extension Rejection Notification | 25 | 0 | 0 | 2 |
| ✅ | `tsmt.035.001.03` **latest** | Status Extension Request | 15 | 0 | 0 | 1 |
| ✅ | `tsmt.036.001.03` **latest** | Status Extension Request Notification | 28 | 0 | 0 | 2 |
| ✅ | `tsmt.037.001.03` **latest** | Status Report | 18 | 0 | 0 | 1 |
| ✅ | `tsmt.038.001.03` **latest** | Status Report Request | 7 | 0 | 0 | 0 |
| ✅ | `tsmt.040.001.03` **latest** | Time Out Notification | 28 | 0 | 0 | 3 |
| ✅ | `tsmt.041.001.03` **latest** | Transaction Report | 79 | 0 | 0 | 2 |
| ✅ | `tsmt.042.001.03` **latest** | Transaction Report Request | 34 | 0 | 0 | 2 |
| ✅ | `tsmt.044.001.01` | Intent To Pay Notification | 99 | 0 | 0 | 7 |
| ✅ | `tsmt.044.001.02` **latest** | Intent To Pay Notification | 104 | 0 | 0 | 8 |
| ✅ | `tsmt.045.001.01` | Forward Intent To Pay Notification | 112 | 0 | 0 | 9 |
| ✅ | `tsmt.045.001.02` **latest** | Forward Intent To Pay Notification | 117 | 0 | 0 | 10 |
| ✅ | `tsmt.046.001.01` **latest** | Intent To Pay Report | 20 | 0 | 1 | 1 |
| ✅ | `tsmt.047.001.01` **latest** | Special Request | 14 | 0 | 0 | 1 |
| ✅ | `tsmt.048.001.01` **latest** | Special Notification | 30 | 0 | 0 | 3 |
| ✅ | `tsmt.049.001.01` **latest** | Role And Baseline Acceptance | 13 | 0 | 0 | 0 |
| ✅ | `tsmt.050.001.01` **latest** | Role And Baseline Rejection | 15 | 0 | 0 | 0 |
| ✅ | `tsmt.051.001.01` **latest** | Role And Baseline Acceptance Notification | 25 | 0 | 0 | 2 |
| ✅ | `tsmt.052.001.01` **latest** | Role And Baseline Rejection Notification | 27 | 0 | 0 | 2 |
| ✅ | `tsmt.053.001.01` **latest** | Invoice Payment Reconciliation Advice | 4,094 | 0 | 82 | 168 |
| ✅ | `tsmt.054.001.01` **latest** | Invoice Payment Reconciliation Status | 4,094 | 0 | 82 | 168 |
| ✅ | `tsmt.055.001.01` **latest** | Party Event Advice | 2,264 | 0 | 63 | 83 |

[All areas](../MessageCoverage.md)
