# secl: Securities Clearing

23 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `secl.001.001.03` | Trade Leg Notification | 524 | 8 | 6 | 0 |
| ✅ | `secl.001.001.04` | Trade Leg Notification | 548 | 9 | 6 | 0 |
| ✅ | `secl.001.001.05` **latest** | Trade Leg Notification | 559 | 8 | 6 | 0 |
| ✅ | `secl.002.001.03` | Trade Leg Notification Cancellation | 524 | 8 | 6 | 0 |
| ✅ | `secl.002.001.04` | Trade Leg Notification Cancellation | 548 | 9 | 6 | 0 |
| ✅ | `secl.002.001.05` **latest** | Trade Leg Notification Cancellation | 567 | 8 | 6 | 0 |
| ✅ | `secl.003.001.03` | Trade Leg Statement | 605 | 8 | 8 | 0 |
| ✅ | `secl.003.001.04` | Trade Leg Statement | 632 | 9 | 8 | 0 |
| ✅ | `secl.003.001.05` **latest** | Trade Leg Statement | 643 | 8 | 8 | 0 |
| ✅ | `secl.004.001.03` | Net Position | 359 | 7 | 6 | 0 |
| ✅ | `secl.004.001.04` **latest** | Net Position | 371 | 8 | 6 | 0 |
| ✅ | `secl.005.001.01` | Margin Report | 178 | 4 | 4 | 0 |
| ✅ | `secl.005.001.02` **latest** | Margin Report | 245 | 9 | 6 | 0 |
| ✅ | `secl.006.001.01` | Default Fund Contribution Report | 124 | 0 | 2 | 0 |
| ✅ | `secl.006.001.02` **latest** | Default Fund Contribution Report | 116 | 0 | 2 | 0 |
| ✅ | `secl.007.001.02` | Buy In Notification | 186 | 5 | 3 | 0 |
| ✅ | `secl.007.001.03` **latest** | Buy In Notification | 206 | 5 | 3 | 0 |
| ✅ | `secl.008.001.02` | Buy In Response | 192 | 4 | 3 | 0 |
| ✅ | `secl.008.001.03` **latest** | Buy In Response | 210 | 4 | 3 | 0 |
| ✅ | `secl.009.001.02` | Buy In Confirmation | 222 | 4 | 3 | 0 |
| ✅ | `secl.009.001.03` **latest** | Buy In Confirmation | 240 | 4 | 3 | 0 |
| ✅ | `secl.010.001.03` | Settlement Obligation Report | 657 | 5 | 3 | 0 |
| ✅ | `secl.010.001.04` **latest** | Settlement Obligation Report | 692 | 5 | 7 | 0 |

[All areas](../MessageCoverage.md)
