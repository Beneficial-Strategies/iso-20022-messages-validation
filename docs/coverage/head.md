# head: Business Application Header

5 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `head.001.001.01` | Business Application Header | 369 | 1 | 0 | 12 |
| ✅ | `head.001.001.02` | Business Application Header | 558 | 1 | 0 | 24 |
| ✅ | `head.001.001.03` | Business Application Header | 563 | 1 | 0 | 24 |
| ✅ | `head.001.001.04` **latest** | Business Application Header | 607 | 1 | 0 | 24 |
| ✅ | `head.002.001.01` **latest** | Business File Header | 18 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
