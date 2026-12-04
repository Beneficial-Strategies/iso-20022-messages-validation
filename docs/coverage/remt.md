# remt: Payments Remittance Advice

10 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `remt.001.001.01` | Remittance Advice | 739 | 0 | 1 | 37 |
| ✅ | `remt.001.001.02` | Remittance Advice | 739 | 0 | 1 | 37 |
| ✅ | `remt.001.001.03` | Remittance Advice | 743 | 0 | 1 | 37 |
| ✅ | `remt.001.001.04` | Remittance Advice | 1,014 | 0 | 1 | 54 |
| ✅ | `remt.001.001.05` | Remittance Advice | 1,014 | 2 | 3 | 54 |
| ✅ | `remt.001.001.06` | Remittance Advice | 1,053 | 2 | 5 | 53 |
| ✅ | `remt.001.001.07` **latest** | Remittance Advice | 1,057 | 2 | 5 | 53 |
| ✅ | `remt.002.001.01` | Remittance Location Advice | 211 | 0 | 1 | 9 |
| ✅ | `remt.002.001.02` | Remittance Location Advice | 310 | 0 | 1 | 15 |
| ✅ | `remt.002.001.03` **latest** | Remittance Location Advice | 331 | 0 | 1 | 15 |

[All areas](../MessageCoverage.md)
