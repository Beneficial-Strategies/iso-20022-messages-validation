# casr: Settlement Reporting

6 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `casr.001.001.01` | Settlement Reporting Initiation | 275 | 0 | 1 | 10 |
| ✅ | `casr.001.001.03` | Settlement Reporting Initiation | 340 | 0 | 1 | 9 |
| ✅ | `casr.001.001.04` **latest** | Settlement Reporting Initiation | 389 | 0 | 0 | 1 |
| ✅ | `casr.002.001.01` | Settlement Reporting Response | 227 | 0 | 1 | 9 |
| ✅ | `casr.002.001.03` | Settlement Reporting Response | 305 | 0 | 1 | 9 |
| ✅ | `casr.002.001.04` **latest** | Settlement Reporting Response | 359 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
