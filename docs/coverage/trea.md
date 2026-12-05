# trea: Treasury

13 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `trea.001.001.02` **latest** | Create Non Deliverable Forward Opening | 157 | 0 | 0 | 0 |
| ✅ | `trea.002.001.02` **latest** | Amend Non Deliverable Forward Opening | 160 | 0 | 0 | 0 |
| ✅ | `trea.003.001.02` **latest** | Cancel Non Deliverable Forward Opening | 155 | 0 | 0 | 0 |
| ✅ | `trea.004.001.02` **latest** | Create Non Deliverable Forward Valuation | 156 | 0 | 0 | 0 |
| ✅ | `trea.005.001.02` **latest** | Amend Non Deliverable Forward Valuation | 159 | 0 | 0 | 0 |
| ✅ | `trea.006.001.02` **latest** | Cancel Non Deliverable Forward Valuation | 154 | 0 | 0 | 0 |
| ✅ | `trea.007.001.02` **latest** | Non Deliverable Forward Notification | 266 | 0 | 0 | 0 |
| ✅ | `trea.008.001.02` **latest** | Status Notification | 17 | 0 | 0 | 0 |
| ✅ | `trea.009.001.02` **latest** | Create Foreign Exchange Option | 181 | 0 | 1 | 0 |
| ✅ | `trea.010.001.02` **latest** | Amend Foreign Exchange Option | 184 | 0 | 1 | 0 |
| ✅ | `trea.011.001.02` **latest** | Cancel Foreign Exchange Option | 181 | 0 | 1 | 0 |
| ✅ | `trea.012.001.02` **latest** | Foreign Exchange Option Notification | 248 | 0 | 1 | 0 |
| ✅ | `trea.013.001.01` **latest** | Withdrawal Notification | 3 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
