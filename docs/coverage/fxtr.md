# fxtr: Foreign Exchange Trade

48 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `fxtr.008.001.04` | Foreign Exchange Trade Status Notification | 112 | 0 | 6 |
| ✅ | `fxtr.008.001.05` | Foreign Exchange Trade Status Notification | 208 | 0 | 9 |
| ✅ | `fxtr.008.001.06` | Foreign Exchange Trade Status Notification | 224 | 4 | 10 |
| ✅ | `fxtr.008.001.07` | Foreign Exchange Trade Status Notification | 238 | 4 | 11 |
| ✅ | `fxtr.008.001.08` **latest** | Foreign Exchange Trade Status Notification | 241 | 4 | 12 |
| ✅ | `fxtr.013.001.02` | Withdrawal Notification | 3 | 0 | 0 |
| ✅ | `fxtr.013.001.03` **latest** | Foreign Exchange Trade Withdrawal Notification | 10 | 0 | 2 |
| ✅ | `fxtr.014.001.02` | Foreign Exchange Trade Instruction | 656 | 0 | 21 |
| ✅ | `fxtr.014.001.03` | Foreign Exchange Trade Instruction | 753 | 0 | 24 |
| ✅ | `fxtr.014.001.04` | Foreign Exchange Trade Instruction | 792 | 5 | 25 |
| ✅ | `fxtr.014.001.05` | Foreign Exchange Trade Instruction | 820 | 5 | 26 |
| ✅ | `fxtr.014.001.06` **latest** | Foreign Exchange Trade Instruction | 844 | 7 | 28 |
| ✅ | `fxtr.015.001.02` | Foreign Exchange Trade Instruction Amendment | 663 | 0 | 21 |
| ✅ | `fxtr.015.001.03` | Foreign Exchange Trade Instruction Amendment | 760 | 0 | 24 |
| ✅ | `fxtr.015.001.04` | Foreign Exchange Trade Instruction Amendment | 799 | 5 | 25 |
| ✅ | `fxtr.015.001.05` | Foreign Exchange Trade Instruction Amendment | 827 | 5 | 26 |
| ✅ | `fxtr.015.001.06` **latest** | Foreign Exchange Trade Instruction Amendment | 851 | 7 | 28 |
| ✅ | `fxtr.016.001.02` | Foreign Exchange Trade Instruction Cancellation | 662 | 0 | 21 |
| ✅ | `fxtr.016.001.03` | Foreign Exchange Trade Instruction Cancellation | 759 | 0 | 24 |
| ✅ | `fxtr.016.001.04` | Foreign Exchange Trade Instruction Cancellation | 798 | 5 | 25 |
| ✅ | `fxtr.016.001.05` | Foreign Exchange Trade Instruction Cancellation | 826 | 5 | 26 |
| ✅ | `fxtr.016.001.06` **latest** | Foreign Exchange Trade Instruction Cancellation | 850 | 7 | 28 |
| ✅ | `fxtr.017.001.02` | Foreign Exchange Trade Status And Details Notification | 719 | 2 | 25 |
| ✅ | `fxtr.017.001.03` | Foreign Exchange Trade Status And Details Notification | 816 | 2 | 28 |
| ✅ | `fxtr.017.001.04` | Foreign Exchange Trade Status And Details Notification | 864 | 7 | 29 |
| ✅ | `fxtr.017.001.05` | Foreign Exchange Trade Status And Details Notification | 906 | 7 | 30 |
| ✅ | `fxtr.017.001.06` **latest** | Foreign Exchange Trade Status And Details Notification | 930 | 11 | 32 |
| ✅ | `fxtr.030.001.02` | Foreign Exchange Trade Bulk Status Notification | 120 | 0 | 7 |
| ✅ | `fxtr.030.001.03` | Foreign Exchange Trade Bulk Status Notification | 216 | 0 | 10 |
| ✅ | `fxtr.030.001.04` | Foreign Exchange Trade Bulk Status Notification | 218 | 0 | 11 |
| ✅ | `fxtr.030.001.05` | Foreign Exchange Trade Bulk Status Notification | 248 | 4 | 13 |
| ✅ | `fxtr.030.001.06` **latest** | Foreign Exchange Trade Bulk Status Notification | 252 | 4 | 14 |
| ✅ | `fxtr.031.001.01` | Foreign Exchange Trade Capture Report | 287 | 8 | 30 |
| ✅ | `fxtr.031.001.02` **latest** | Foreign Exchange Trade Capture Report | 307 | 10 | 29 |
| ✅ | `fxtr.032.001.01` | Foreign Exchange Trade Capture Report Request | 38 | 2 | 4 |
| ✅ | `fxtr.032.001.02` **latest** | Foreign Exchange Trade Capture Report Request | 38 | 2 | 4 |
| ✅ | `fxtr.033.001.01` | Foreign Exchange Trade Capture Report Acknowledgement | 16 | 1 | 2 |
| ✅ | `fxtr.033.001.02` **latest** | Foreign Exchange Trade Capture Report Acknowledgement | 16 | 1 | 2 |
| ✅ | `fxtr.034.001.01` | Foreign Exchange Trade Confirmation Request | 156 | 3 | 17 |
| ✅ | `fxtr.034.001.02` **latest** | Foreign Exchange Trade Confirmation Request | 157 | 3 | 17 |
| ✅ | `fxtr.035.001.01` | Foreign Exchange Trade Confirmation Request Amendment Request | 229 | 3 | 24 |
| ✅ | `fxtr.035.001.02` **latest** | Foreign Exchange Trade Confirmation Request Amendment Request | 238 | 3 | 24 |
| ✅ | `fxtr.036.001.01` | Foreign Exchange Trade Confirmation Request Cancellation Request | 106 | 0 | 10 |
| ✅ | `fxtr.036.001.02` **latest** | Foreign Exchange Trade Confirmation Request Cancellation Request | 114 | 0 | 10 |
| ✅ | `fxtr.037.001.01` | Foreign Exchange Trade Confirmation Status Advice | 241 | 4 | 23 |
| ✅ | `fxtr.037.001.02` **latest** | Foreign Exchange Trade Confirmation Status Advice | 251 | 4 | 23 |
| ✅ | `fxtr.038.001.01` | Foreign Exchange Trade Confirmation Status Advice Acknowledgement | 34 | 0 | 6 |
| ✅ | `fxtr.038.001.02` **latest** | Foreign Exchange Trade Confirmation Status Advice Acknowledgement | 34 | 0 | 6 |

[All areas](../MessageCoverage.md)
