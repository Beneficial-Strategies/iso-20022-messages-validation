# cafc

6 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `cafc.001.001.01` | Fee Collection Initiation | 391 | 0 | 1 | 0 |
| ✅ | `cafc.001.001.03` | Fee Collection Initiation | 455 | 0 | 1 | 0 |
| ✅ | `cafc.001.001.04` **latest** | Fee Collection Initiation | 661 | 0 | 0 | 0 |
| ✅ | `cafc.002.001.01` | Fee Collection Response | 304 | 0 | 1 | 0 |
| ✅ | `cafc.002.001.03` | Fee Collection Response | 463 | 0 | 1 | 0 |
| ✅ | `cafc.002.001.04` **latest** | Fee Collection Response | 612 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
