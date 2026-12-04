# caad

27 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `caad.001.001.01` | Batch Management Initiation | 215 | 0 | 1 | 10 |
| ✅ | `caad.001.001.03` | Batch Management Initiation | 258 | 0 | 1 | 8 |
| ✅ | `caad.001.001.04` **latest** | Batch Management Initiation | 249 | 0 | 0 | 1 |
| ✅ | `caad.002.001.01` | Batch Management Response | 231 | 0 | 1 | 10 |
| ✅ | `caad.002.001.03` | Batch Management Response | 279 | 0 | 1 | 10 |
| ✅ | `caad.002.001.04` **latest** | Batch Management Response | 271 | 0 | 0 | 1 |
| ✅ | `caad.003.001.01` | Batch Transfer Initiation | 351 | 0 | 1 | 10 |
| ✅ | `caad.003.001.03` | Batch Transfer Initiation | 351 | 0 | 1 | 9 |
| ✅ | `caad.003.001.04` **latest** | Batch Transfer Initiation | 292 | 0 | 0 | 2 |
| ✅ | `caad.004.001.01` | Batch Transfer Response | 352 | 0 | 1 | 10 |
| ✅ | `caad.004.001.03` | Batch Transfer Response | 358 | 0 | 1 | 10 |
| ✅ | `caad.004.001.04` **latest** | Batch Transfer Response | 299 | 0 | 0 | 2 |
| ✅ | `caad.005.001.02` | Reconciliation Initiation | 236 | 0 | 1 | 16 |
| ✅ | `caad.005.001.04` | Reconciliation Initiation | 280 | 0 | 1 | 15 |
| ✅ | `caad.005.001.05` **latest** | Reconciliation Initiation | 269 | 0 | 0 | 6 |
| ✅ | `caad.006.001.02` | Reconciliation Response | 240 | 0 | 1 | 16 |
| ✅ | `caad.006.001.04` | Reconciliation Response | 288 | 0 | 1 | 16 |
| ✅ | `caad.006.001.05` **latest** | Reconciliation Response | 277 | 0 | 0 | 6 |
| ✅ | `caad.007.001.02` | Error | 173 | 0 | 1 | 10 |
| ✅ | `caad.007.001.04` | Error | 243 | 0 | 1 | 9 |
| ✅ | `caad.007.001.05` **latest** | Error | 240 | 0 | 0 | 0 |
| ✅ | `caad.008.001.02` | Administrative Initiation | 1,868 | 0 | 1 | 26 |
| ✅ | `caad.008.001.03` **latest** | Administrative Initiation | 2,141 | 0 | 0 | 11 |
| ✅ | `caad.009.001.02` | Administrative Response | 1,869 | 0 | 1 | 26 |
| ✅ | `caad.009.001.03` **latest** | Administrative Response | 2,143 | 0 | 0 | 11 |
| ✅ | `caad.010.001.02` | Custom Report | 246 | 0 | 1 | 7 |
| ✅ | `caad.010.001.03` **latest** | Custom Report | 232 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
