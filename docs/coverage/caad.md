# caad

27 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `caad.001.001.01` | Batch Management Initiation | 225 | 0 | 1 | 0 |
| ✅ | `caad.001.001.03` | Batch Management Initiation | 266 | 0 | 1 | 0 |
| ✅ | `caad.001.001.04` **latest** | Batch Management Initiation | 250 | 0 | 0 | 0 |
| ✅ | `caad.002.001.01` | Batch Management Response | 241 | 0 | 1 | 0 |
| ✅ | `caad.002.001.03` | Batch Management Response | 289 | 0 | 1 | 0 |
| ✅ | `caad.002.001.04` **latest** | Batch Management Response | 272 | 0 | 0 | 0 |
| ✅ | `caad.003.001.01` | Batch Transfer Initiation | 361 | 0 | 1 | 0 |
| ✅ | `caad.003.001.03` | Batch Transfer Initiation | 360 | 0 | 1 | 0 |
| ✅ | `caad.003.001.04` **latest** | Batch Transfer Initiation | 294 | 0 | 0 | 0 |
| ✅ | `caad.004.001.01` | Batch Transfer Response | 362 | 0 | 1 | 0 |
| ✅ | `caad.004.001.03` | Batch Transfer Response | 368 | 0 | 1 | 0 |
| ✅ | `caad.004.001.04` **latest** | Batch Transfer Response | 301 | 0 | 0 | 0 |
| ✅ | `caad.005.001.02` | Reconciliation Initiation | 252 | 0 | 1 | 0 |
| ✅ | `caad.005.001.04` | Reconciliation Initiation | 295 | 0 | 1 | 0 |
| ✅ | `caad.005.001.05` **latest** | Reconciliation Initiation | 275 | 0 | 0 | 0 |
| ✅ | `caad.006.001.02` | Reconciliation Response | 256 | 0 | 1 | 0 |
| ✅ | `caad.006.001.04` | Reconciliation Response | 304 | 0 | 1 | 0 |
| ✅ | `caad.006.001.05` **latest** | Reconciliation Response | 283 | 0 | 0 | 0 |
| ✅ | `caad.007.001.02` | Error | 183 | 0 | 1 | 0 |
| ✅ | `caad.007.001.04` | Error | 252 | 0 | 1 | 0 |
| ✅ | `caad.007.001.05` **latest** | Error | 240 | 0 | 0 | 0 |
| ✅ | `caad.008.001.02` | Administrative Initiation | 1,894 | 0 | 1 | 0 |
| ✅ | `caad.008.001.03` **latest** | Administrative Initiation | 2,152 | 0 | 0 | 0 |
| ✅ | `caad.009.001.02` | Administrative Response | 1,895 | 0 | 1 | 0 |
| ✅ | `caad.009.001.03` **latest** | Administrative Response | 2,154 | 0 | 0 | 0 |
| ✅ | `caad.010.001.02` | Custom Report | 253 | 0 | 1 | 0 |
| ✅ | `caad.010.001.03` **latest** | Custom Report | 232 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
