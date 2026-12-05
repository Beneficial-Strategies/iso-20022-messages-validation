# fxtr: Foreign Exchange Trade

48 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `fxtr.008.001.04` | Foreign Exchange Trade Status Notification | 117 | 0 | 1 | 0 |
| ✅ | `fxtr.008.001.05` | Foreign Exchange Trade Status Notification | 216 | 0 | 1 | 0 |
| ✅ | `fxtr.008.001.06` | Foreign Exchange Trade Status Notification | 233 | 4 | 2 | 0 |
| ✅ | `fxtr.008.001.07` | Foreign Exchange Trade Status Notification | 248 | 4 | 2 | 0 |
| ✅ | `fxtr.008.001.08` **latest** | Foreign Exchange Trade Status Notification | 252 | 4 | 2 | 0 |
| ✅ | `fxtr.013.001.02` | Withdrawal Notification | 3 | 0 | 0 | 0 |
| ✅ | `fxtr.013.001.03` **latest** | Foreign Exchange Trade Withdrawal Notification | 11 | 0 | 1 | 0 |
| ✅ | `fxtr.014.001.02` | Foreign Exchange Trade Instruction | 676 | 0 | 1 | 0 |
| ✅ | `fxtr.014.001.03` | Foreign Exchange Trade Instruction | 776 | 0 | 1 | 0 |
| ✅ | `fxtr.014.001.04` | Foreign Exchange Trade Instruction | 816 | 5 | 2 | 0 |
| ✅ | `fxtr.014.001.05` | Foreign Exchange Trade Instruction | 845 | 5 | 2 | 0 |
| ✅ | `fxtr.014.001.06` **latest** | Foreign Exchange Trade Instruction | 871 | 7 | 2 | 0 |
| ✅ | `fxtr.015.001.02` | Foreign Exchange Trade Instruction Amendment | 683 | 0 | 1 | 0 |
| ✅ | `fxtr.015.001.03` | Foreign Exchange Trade Instruction Amendment | 783 | 0 | 1 | 0 |
| ✅ | `fxtr.015.001.04` | Foreign Exchange Trade Instruction Amendment | 823 | 5 | 2 | 0 |
| ✅ | `fxtr.015.001.05` | Foreign Exchange Trade Instruction Amendment | 852 | 5 | 2 | 0 |
| ✅ | `fxtr.015.001.06` **latest** | Foreign Exchange Trade Instruction Amendment | 878 | 7 | 2 | 0 |
| ✅ | `fxtr.016.001.02` | Foreign Exchange Trade Instruction Cancellation | 682 | 0 | 1 | 0 |
| ✅ | `fxtr.016.001.03` | Foreign Exchange Trade Instruction Cancellation | 782 | 0 | 1 | 0 |
| ✅ | `fxtr.016.001.04` | Foreign Exchange Trade Instruction Cancellation | 822 | 5 | 2 | 0 |
| ✅ | `fxtr.016.001.05` | Foreign Exchange Trade Instruction Cancellation | 851 | 5 | 2 | 0 |
| ✅ | `fxtr.016.001.06` **latest** | Foreign Exchange Trade Instruction Cancellation | 877 | 7 | 2 | 0 |
| ✅ | `fxtr.017.001.02` | Foreign Exchange Trade Status And Details Notification | 743 | 2 | 1 | 0 |
| ✅ | `fxtr.017.001.03` | Foreign Exchange Trade Status And Details Notification | 843 | 2 | 1 | 0 |
| ✅ | `fxtr.017.001.04` | Foreign Exchange Trade Status And Details Notification | 892 | 7 | 2 | 0 |
| ✅ | `fxtr.017.001.05` | Foreign Exchange Trade Status And Details Notification | 935 | 7 | 2 | 0 |
| ✅ | `fxtr.017.001.06` **latest** | Foreign Exchange Trade Status And Details Notification | 961 | 11 | 2 | 0 |
| ✅ | `fxtr.030.001.02` | Foreign Exchange Trade Bulk Status Notification | 125 | 0 | 2 | 0 |
| ✅ | `fxtr.030.001.03` | Foreign Exchange Trade Bulk Status Notification | 224 | 0 | 2 | 0 |
| ✅ | `fxtr.030.001.04` | Foreign Exchange Trade Bulk Status Notification | 226 | 0 | 3 | 0 |
| ✅ | `fxtr.030.001.05` | Foreign Exchange Trade Bulk Status Notification | 258 | 4 | 4 | 0 |
| ✅ | `fxtr.030.001.06` **latest** | Foreign Exchange Trade Bulk Status Notification | 263 | 4 | 4 | 0 |
| ✅ | `fxtr.031.001.01` | Foreign Exchange Trade Capture Report | 310 | 8 | 7 | 0 |
| ✅ | `fxtr.031.001.02` **latest** | Foreign Exchange Trade Capture Report | 330 | 10 | 6 | 0 |
| ✅ | `fxtr.032.001.01` | Foreign Exchange Trade Capture Report Request | 41 | 2 | 1 | 0 |
| ✅ | `fxtr.032.001.02` **latest** | Foreign Exchange Trade Capture Report Request | 41 | 2 | 1 | 0 |
| ✅ | `fxtr.033.001.01` | Foreign Exchange Trade Capture Report Acknowledgement | 17 | 1 | 1 | 0 |
| ✅ | `fxtr.033.001.02` **latest** | Foreign Exchange Trade Capture Report Acknowledgement | 17 | 1 | 1 | 0 |
| ✅ | `fxtr.034.001.01` | Foreign Exchange Trade Confirmation Request | 168 | 3 | 5 | 0 |
| ✅ | `fxtr.034.001.02` **latest** | Foreign Exchange Trade Confirmation Request | 169 | 3 | 5 | 0 |
| ✅ | `fxtr.035.001.01` | Foreign Exchange Trade Confirmation Request Amendment Request | 248 | 3 | 5 | 0 |
| ✅ | `fxtr.035.001.02` **latest** | Foreign Exchange Trade Confirmation Request Amendment Request | 257 | 3 | 5 | 0 |
| ✅ | `fxtr.036.001.01` | Foreign Exchange Trade Confirmation Request Cancellation Request | 115 | 0 | 1 | 0 |
| ✅ | `fxtr.036.001.02` **latest** | Foreign Exchange Trade Confirmation Request Cancellation Request | 123 | 0 | 1 | 0 |
| ✅ | `fxtr.037.001.01` | Foreign Exchange Trade Confirmation Status Advice | 259 | 4 | 5 | 0 |
| ✅ | `fxtr.037.001.02` **latest** | Foreign Exchange Trade Confirmation Status Advice | 269 | 4 | 5 | 0 |
| ✅ | `fxtr.038.001.01` | Foreign Exchange Trade Confirmation Status Advice Acknowledgement | 38 | 0 | 2 | 0 |
| ✅ | `fxtr.038.001.02` **latest** | Foreign Exchange Trade Confirmation Status Advice Acknowledgement | 38 | 0 | 2 | 0 |

[All areas](../MessageCoverage.md)
