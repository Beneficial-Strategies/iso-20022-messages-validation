# cafr: Fraud Reporting and Disposition

12 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `cafr.001.001.01` | Fraud Reporting Initiation | 284 | 0 | 1 | 14 |
| ✅ | `cafr.001.001.03` | Fraud Reporting Initiation | 443 | 0 | 1 | 12 |
| ✅ | `cafr.001.001.04` **latest** | Fraud Reporting Initiation | 498 | 0 | 0 | 3 |
| ✅ | `cafr.002.001.01` | Fraud Reporting Response | 164 | 0 | 1 | 3 |
| ✅ | `cafr.002.001.03` | Fraud Reporting Response | 374 | 0 | 1 | 9 |
| ✅ | `cafr.002.001.04` **latest** | Fraud Reporting Response | 449 | 0 | 0 | 0 |
| ✅ | `cafr.003.001.01` | Fraud Disposition Initiation | 170 | 0 | 1 | 7 |
| ✅ | `cafr.003.001.03` | Fraud Disposition Initiation | 388 | 0 | 1 | 12 |
| ✅ | `cafr.003.001.04` **latest** | Fraud Disposition Initiation | 444 | 0 | 0 | 4 |
| ✅ | `cafr.004.001.01` | Fraud Disposition Response | 164 | 0 | 1 | 3 |
| ✅ | `cafr.004.001.03` | Fraud Disposition Response | 374 | 0 | 1 | 9 |
| ✅ | `cafr.004.001.04` **latest** | Fraud Disposition Response | 449 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
