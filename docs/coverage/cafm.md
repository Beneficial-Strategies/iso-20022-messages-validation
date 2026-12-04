# cafm: File Management

6 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `cafm.001.001.01` | File Action Initiation | 220 | 0 | 1 | 11 |
| ✅ | `cafm.001.001.03` | File Action Initiation | 738 | 0 | 1 | 13 |
| ✅ | `cafm.001.001.04` **latest** | File Action Initiation | 844 | 0 | 0 | 2 |
| ✅ | `cafm.002.001.01` | File Action Response | 209 | 0 | 1 | 9 |
| ✅ | `cafm.002.001.03` | File Action Response | 732 | 0 | 1 | 13 |
| ✅ | `cafm.002.001.04` **latest** | File Action Response | 839 | 0 | 0 | 2 |

[All areas](../MessageCoverage.md)
