# canm: Network Management

12 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `canm.001.001.02` | Network Management Initiation | 139 | 0 | 1 | 3 |
| ✅ | `canm.001.001.04` | Network Management Initiation | 119 | 0 | 1 | 1 |
| ✅ | `canm.001.001.05` **latest** | Network Management Initiation | 126 | 0 | 0 | 0 |
| ✅ | `canm.002.001.02` | Network Management Response | 140 | 0 | 1 | 3 |
| ✅ | `canm.002.001.04` | Network Management Response | 125 | 0 | 1 | 2 |
| ✅ | `canm.002.001.05` **latest** | Network Management Response | 132 | 0 | 0 | 0 |
| ✅ | `canm.003.001.02` | Key Exchange Initiation | 181 | 0 | 1 | 10 |
| ✅ | `canm.003.001.04` | Key Exchange Initiation | 205 | 0 | 1 | 9 |
| ✅ | `canm.003.001.05` **latest** | Key Exchange Initiation | 151 | 0 | 0 | 1 |
| ✅ | `canm.004.001.02` | Key Exchange Response | 201 | 0 | 1 | 10 |
| ✅ | `canm.004.001.04` | Key Exchange Response | 213 | 0 | 1 | 10 |
| ✅ | `canm.004.001.05` **latest** | Key Exchange Response | 159 | 0 | 0 | 1 |

[All areas](../MessageCoverage.md)
