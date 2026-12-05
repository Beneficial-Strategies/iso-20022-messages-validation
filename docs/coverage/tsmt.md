# tsmt: Trade Services Management

69 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `tsmt.001.001.03` **latest** | Acknowledgement | 27 | 0 | 0 | 0 |
| ✅ | `tsmt.002.001.03` | Activity Report | 33 | 0 | 0 | 0 |
| ✅ | `tsmt.002.001.04` **latest** | Activity Report | 33 | 0 | 0 | 0 |
| ✅ | `tsmt.003.001.03` **latest** | Activity Report Request | 11 | 0 | 0 | 0 |
| ✅ | `tsmt.004.001.02` **latest** | Activity Report Set Up Request | 10 | 0 | 0 | 0 |
| ✅ | `tsmt.005.001.02` **latest** | Amendment Acceptance | 18 | 0 | 0 | 0 |
| ✅ | `tsmt.006.001.03` **latest** | Amendment Acceptance Notification | 36 | 0 | 0 | 0 |
| ✅ | `tsmt.007.001.02` **latest** | Amendment Rejection | 26 | 0 | 0 | 0 |
| ✅ | `tsmt.008.001.03` **latest** | Amendment Rejection Notification | 44 | 0 | 0 | 0 |
| ✅ | `tsmt.009.001.03` | Baseline Amendment Request | 535 | 3 | 2 | 0 |
| ✅ | `tsmt.009.001.04` | Baseline Amendment Request | 645 | 3 | 2 | 0 |
| ✅ | `tsmt.009.001.05` **latest** | Baseline Amendment Request | 647 | 3 | 3 | 0 |
| ✅ | `tsmt.010.001.03` **latest** | Baseline Match Report | 90 | 0 | 0 | 0 |
| ✅ | `tsmt.011.001.03` | Baseline Report | 175 | 0 | 0 | 0 |
| ✅ | `tsmt.011.001.04` **latest** | Baseline Report | 183 | 0 | 0 | 0 |
| ✅ | `tsmt.012.001.03` | Baseline Re Submission | 537 | 3 | 2 | 0 |
| ✅ | `tsmt.012.001.04` | Baseline Re Submission | 647 | 3 | 2 | 0 |
| ✅ | `tsmt.012.001.05` **latest** | Baseline Re Submission | 649 | 3 | 3 | 0 |
| ✅ | `tsmt.013.001.03` **latest** | Data Set Match Report | 90 | 0 | 0 | 0 |
| ✅ | `tsmt.014.001.03` | Data Set Submission | 694 | 2 | 0 | 0 |
| ✅ | `tsmt.014.001.04` | Data Set Submission | 759 | 2 | 0 | 0 |
| ✅ | `tsmt.014.001.05` **latest** | Data Set Submission | 759 | 2 | 3 | 0 |
| ✅ | `tsmt.015.001.03` **latest** | Delta Report | 86 | 0 | 0 | 0 |
| ✅ | `tsmt.016.001.03` **latest** | Error Report | 40 | 0 | 0 | 0 |
| ✅ | `tsmt.017.001.03` | Forward Data Set Submission Report | 709 | 2 | 0 | 0 |
| ✅ | `tsmt.017.001.04` | Forward Data Set Submission Report | 774 | 2 | 0 | 0 |
| ✅ | `tsmt.017.001.05` **latest** | Forward Data Set Submission Report | 774 | 2 | 3 | 0 |
| ✅ | `tsmt.018.001.03` | Full Push Through Report | 552 | 3 | 2 | 0 |
| ✅ | `tsmt.018.001.04` | Full Push Through Report | 662 | 3 | 2 | 0 |
| ✅ | `tsmt.018.001.05` **latest** | Full Push Through Report | 664 | 3 | 3 | 0 |
| ✅ | `tsmt.019.001.03` | Initial Baseline Submission | 538 | 3 | 2 | 0 |
| ✅ | `tsmt.019.001.04` | Initial Baseline Submission | 648 | 3 | 2 | 0 |
| ✅ | `tsmt.019.001.05` **latest** | Initial Baseline Submission | 650 | 3 | 3 | 0 |
| ✅ | `tsmt.020.001.02` **latest** | Mis Match Acceptance | 15 | 0 | 0 | 0 |
| ✅ | `tsmt.021.001.03` **latest** | Mis Match Acceptance Notification | 30 | 0 | 0 | 0 |
| ✅ | `tsmt.022.001.02` **latest** | Mis Match Rejection | 23 | 0 | 0 | 0 |
| ✅ | `tsmt.023.001.03` **latest** | Mis Match Rejection Notification | 38 | 0 | 0 | 0 |
| ✅ | `tsmt.024.001.03` **latest** | Action Reminder | 30 | 0 | 0 | 0 |
| ✅ | `tsmt.025.001.03` **latest** | Status Change Notification | 24 | 0 | 0 | 0 |
| ✅ | `tsmt.026.001.02` **latest** | Status Change Request | 15 | 0 | 0 | 0 |
| ✅ | `tsmt.027.001.02` **latest** | Status Change Request Acceptance | 13 | 0 | 0 | 0 |
| ✅ | `tsmt.028.001.03` **latest** | Status Change Request Notification | 32 | 0 | 0 | 0 |
| ✅ | `tsmt.029.001.02` **latest** | Status Change Request Rejection | 16 | 0 | 0 | 0 |
| ✅ | `tsmt.030.001.03` **latest** | Status Change Request Rejection Notification | 30 | 0 | 0 | 0 |
| ✅ | `tsmt.031.001.03` **latest** | Status Extension Request Acceptance | 13 | 0 | 0 | 0 |
| ✅ | `tsmt.032.001.03` **latest** | Status Extension Notification | 27 | 0 | 0 | 0 |
| ✅ | `tsmt.033.001.03` **latest** | Status Extension Request Rejection | 16 | 0 | 0 | 0 |
| ✅ | `tsmt.034.001.03` **latest** | Status Extension Rejection Notification | 27 | 0 | 0 | 0 |
| ✅ | `tsmt.035.001.03` **latest** | Status Extension Request | 16 | 0 | 0 | 0 |
| ✅ | `tsmt.036.001.03` **latest** | Status Extension Request Notification | 30 | 0 | 0 | 0 |
| ✅ | `tsmt.037.001.03` **latest** | Status Report | 19 | 0 | 0 | 0 |
| ✅ | `tsmt.038.001.03` **latest** | Status Report Request | 7 | 0 | 0 | 0 |
| ✅ | `tsmt.040.001.03` **latest** | Time Out Notification | 31 | 0 | 0 | 0 |
| ✅ | `tsmt.041.001.03` **latest** | Transaction Report | 81 | 0 | 0 | 0 |
| ✅ | `tsmt.042.001.03` **latest** | Transaction Report Request | 36 | 0 | 0 | 0 |
| ✅ | `tsmt.044.001.01` | Intent To Pay Notification | 106 | 0 | 0 | 0 |
| ✅ | `tsmt.044.001.02` **latest** | Intent To Pay Notification | 112 | 0 | 0 | 0 |
| ✅ | `tsmt.045.001.01` | Forward Intent To Pay Notification | 121 | 0 | 0 | 0 |
| ✅ | `tsmt.045.001.02` **latest** | Forward Intent To Pay Notification | 127 | 0 | 0 | 0 |
| ✅ | `tsmt.046.001.01` **latest** | Intent To Pay Report | 21 | 0 | 1 | 0 |
| ✅ | `tsmt.047.001.01` **latest** | Special Request | 15 | 0 | 0 | 0 |
| ✅ | `tsmt.048.001.01` **latest** | Special Notification | 33 | 0 | 0 | 0 |
| ✅ | `tsmt.049.001.01` **latest** | Role And Baseline Acceptance | 13 | 0 | 0 | 0 |
| ✅ | `tsmt.050.001.01` **latest** | Role And Baseline Rejection | 15 | 0 | 0 | 0 |
| ✅ | `tsmt.051.001.01` **latest** | Role And Baseline Acceptance Notification | 27 | 0 | 0 | 0 |
| ✅ | `tsmt.052.001.01` **latest** | Role And Baseline Rejection Notification | 29 | 0 | 0 | 0 |
| ✅ | `tsmt.053.001.01` **latest** | Invoice Payment Reconciliation Advice | 4,262 | 0 | 82 | 0 |
| ✅ | `tsmt.054.001.01` **latest** | Invoice Payment Reconciliation Status | 4,262 | 0 | 82 | 0 |
| ✅ | `tsmt.055.001.01` **latest** | Party Event Advice | 2,347 | 0 | 63 | 0 |

[All areas](../MessageCoverage.md)
