# admi: Administration

15 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `admi.002.001.01` **latest** | Message Reject | 10 | 0 | 0 | 0 |
| ✅ | `admi.004.001.01` | System Event Notification | 6 | 0 | 0 | 0 |
| ✅ | `admi.004.001.02` **latest** | System Event Notification | 6 | 0 | 0 | 0 |
| ✅ | `admi.005.001.01` | Report Query Request | 242 | 2 | 1 | 9 |
| ✅ | `admi.005.001.02` **latest** | Report Query Request | 246 | 2 | 1 | 9 |
| ✅ | `admi.006.001.01` **latest** | Resend Request | 60 | 0 | 1 | 2 |
| ✅ | `admi.007.001.01` **latest** | Receipt Acknowledgement | 40 | 0 | 1 | 0 |
| ✅ | `admi.009.001.01` | Static Data Request | 7 | 0 | 0 | 0 |
| ✅ | `admi.009.001.02` **latest** | Static Data Request | 10 | 0 | 1 | 0 |
| ✅ | `admi.010.001.01` | Static Data Report | 15 | 0 | 0 | 0 |
| ✅ | `admi.010.001.02` **latest** | Static Data Report | 18 | 0 | 1 | 0 |
| ✅ | `admi.011.001.01` **latest** | System Event Acknowledgement | 12 | 0 | 1 | 0 |
| ✅ | `admi.017.001.01` | Processing Request | 36 | 0 | 0 | 1 |
| ✅ | `admi.017.001.02` **latest** | Processing Request | 39 | 0 | 1 | 1 |
| ✅ | `admi.024.001.01` **latest** | Notification Of Correspondence | 438 | 1 | 1 | 19 |

[All areas](../MessageCoverage.md)
