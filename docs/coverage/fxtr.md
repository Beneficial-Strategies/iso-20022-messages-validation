# fxtr: Foreign Exchange Trade

48 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `fxtr.008.001.04` | Foreign Exchange Trade Status Notification | 112 | 0 | 1 | 5 |
| ✅ | `fxtr.008.001.05` | Foreign Exchange Trade Status Notification | 208 | 0 | 1 | 8 |
| ✅ | `fxtr.008.001.06` | Foreign Exchange Trade Status Notification | 224 | 4 | 2 | 9 |
| ✅ | `fxtr.008.001.07` | Foreign Exchange Trade Status Notification | 238 | 4 | 2 | 10 |
| ✅ | `fxtr.008.001.08` **latest** | Foreign Exchange Trade Status Notification | 241 | 4 | 2 | 11 |
| ✅ | `fxtr.013.001.02` | Withdrawal Notification | 3 | 0 | 0 | 0 |
| ✅ | `fxtr.013.001.03` **latest** | Foreign Exchange Trade Withdrawal Notification | 10 | 0 | 1 | 1 |
| ✅ | `fxtr.014.001.02` | Foreign Exchange Trade Instruction | 656 | 0 | 1 | 20 |
| ✅ | `fxtr.014.001.03` | Foreign Exchange Trade Instruction | 753 | 0 | 1 | 23 |
| ✅ | `fxtr.014.001.04` | Foreign Exchange Trade Instruction | 792 | 5 | 2 | 24 |
| ✅ | `fxtr.014.001.05` | Foreign Exchange Trade Instruction | 820 | 5 | 2 | 25 |
| ✅ | `fxtr.014.001.06` **latest** | Foreign Exchange Trade Instruction | 844 | 7 | 2 | 27 |
| ✅ | `fxtr.015.001.02` | Foreign Exchange Trade Instruction Amendment | 663 | 0 | 1 | 20 |
| ✅ | `fxtr.015.001.03` | Foreign Exchange Trade Instruction Amendment | 760 | 0 | 1 | 23 |
| ✅ | `fxtr.015.001.04` | Foreign Exchange Trade Instruction Amendment | 799 | 5 | 2 | 24 |
| ✅ | `fxtr.015.001.05` | Foreign Exchange Trade Instruction Amendment | 827 | 5 | 2 | 25 |
| ✅ | `fxtr.015.001.06` **latest** | Foreign Exchange Trade Instruction Amendment | 851 | 7 | 2 | 27 |
| ✅ | `fxtr.016.001.02` | Foreign Exchange Trade Instruction Cancellation | 662 | 0 | 1 | 20 |
| ✅ | `fxtr.016.001.03` | Foreign Exchange Trade Instruction Cancellation | 759 | 0 | 1 | 23 |
| ✅ | `fxtr.016.001.04` | Foreign Exchange Trade Instruction Cancellation | 798 | 5 | 2 | 24 |
| ✅ | `fxtr.016.001.05` | Foreign Exchange Trade Instruction Cancellation | 826 | 5 | 2 | 25 |
| ✅ | `fxtr.016.001.06` **latest** | Foreign Exchange Trade Instruction Cancellation | 850 | 7 | 2 | 27 |
| ✅ | `fxtr.017.001.02` | Foreign Exchange Trade Status And Details Notification | 719 | 2 | 1 | 24 |
| ✅ | `fxtr.017.001.03` | Foreign Exchange Trade Status And Details Notification | 816 | 2 | 1 | 27 |
| ✅ | `fxtr.017.001.04` | Foreign Exchange Trade Status And Details Notification | 864 | 7 | 2 | 28 |
| ✅ | `fxtr.017.001.05` | Foreign Exchange Trade Status And Details Notification | 906 | 7 | 2 | 29 |
| ✅ | `fxtr.017.001.06` **latest** | Foreign Exchange Trade Status And Details Notification | 930 | 11 | 2 | 31 |
| ✅ | `fxtr.030.001.02` | Foreign Exchange Trade Bulk Status Notification | 120 | 0 | 2 | 5 |
| ✅ | `fxtr.030.001.03` | Foreign Exchange Trade Bulk Status Notification | 216 | 0 | 2 | 8 |
| ✅ | `fxtr.030.001.04` | Foreign Exchange Trade Bulk Status Notification | 218 | 0 | 3 | 8 |
| ✅ | `fxtr.030.001.05` | Foreign Exchange Trade Bulk Status Notification | 248 | 4 | 4 | 10 |
| ✅ | `fxtr.030.001.06` **latest** | Foreign Exchange Trade Bulk Status Notification | 252 | 4 | 4 | 11 |
| ✅ | `fxtr.031.001.01` | Foreign Exchange Trade Capture Report | 287 | 8 | 7 | 23 |
| ✅ | `fxtr.031.001.02` **latest** | Foreign Exchange Trade Capture Report | 307 | 10 | 6 | 23 |
| ✅ | `fxtr.032.001.01` | Foreign Exchange Trade Capture Report Request | 38 | 2 | 1 | 3 |
| ✅ | `fxtr.032.001.02` **latest** | Foreign Exchange Trade Capture Report Request | 38 | 2 | 1 | 3 |
| ✅ | `fxtr.033.001.01` | Foreign Exchange Trade Capture Report Acknowledgement | 16 | 1 | 1 | 1 |
| ✅ | `fxtr.033.001.02` **latest** | Foreign Exchange Trade Capture Report Acknowledgement | 16 | 1 | 1 | 1 |
| ✅ | `fxtr.034.001.01` | Foreign Exchange Trade Confirmation Request | 156 | 3 | 5 | 12 |
| ✅ | `fxtr.034.001.02` **latest** | Foreign Exchange Trade Confirmation Request | 157 | 3 | 5 | 12 |
| ✅ | `fxtr.035.001.01` | Foreign Exchange Trade Confirmation Request Amendment Request | 229 | 3 | 5 | 19 |
| ✅ | `fxtr.035.001.02` **latest** | Foreign Exchange Trade Confirmation Request Amendment Request | 238 | 3 | 5 | 19 |
| ✅ | `fxtr.036.001.01` | Foreign Exchange Trade Confirmation Request Cancellation Request | 106 | 0 | 1 | 9 |
| ✅ | `fxtr.036.001.02` **latest** | Foreign Exchange Trade Confirmation Request Cancellation Request | 114 | 0 | 1 | 9 |
| ✅ | `fxtr.037.001.01` | Foreign Exchange Trade Confirmation Status Advice | 241 | 4 | 5 | 18 |
| ✅ | `fxtr.037.001.02` **latest** | Foreign Exchange Trade Confirmation Status Advice | 251 | 4 | 5 | 18 |
| ✅ | `fxtr.038.001.01` | Foreign Exchange Trade Confirmation Status Advice Acknowledgement | 34 | 0 | 2 | 4 |
| ✅ | `fxtr.038.001.02` **latest** | Foreign Exchange Trade Confirmation Status Advice Acknowledgement | 34 | 0 | 2 | 4 |

[All areas](../MessageCoverage.md)
