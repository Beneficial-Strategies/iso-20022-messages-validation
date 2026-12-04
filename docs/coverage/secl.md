# secl: Securities Clearing

23 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `secl.001.001.03` | Trade Leg Notification | 510 | 8 | 6 | 14 |
| ✅ | `secl.001.001.04` | Trade Leg Notification | 534 | 9 | 6 | 14 |
| ✅ | `secl.001.001.05` **latest** | Trade Leg Notification | 544 | 8 | 6 | 15 |
| ✅ | `secl.002.001.03` | Trade Leg Notification Cancellation | 510 | 8 | 6 | 14 |
| ✅ | `secl.002.001.04` | Trade Leg Notification Cancellation | 534 | 9 | 6 | 14 |
| ✅ | `secl.002.001.05` **latest** | Trade Leg Notification Cancellation | 551 | 8 | 6 | 16 |
| ✅ | `secl.003.001.03` | Trade Leg Statement | 586 | 8 | 8 | 19 |
| ✅ | `secl.003.001.04` | Trade Leg Statement | 613 | 9 | 8 | 19 |
| ✅ | `secl.003.001.05` **latest** | Trade Leg Statement | 623 | 8 | 8 | 20 |
| ✅ | `secl.004.001.03` | Net Position | 341 | 7 | 6 | 18 |
| ✅ | `secl.004.001.04` **latest** | Net Position | 353 | 8 | 6 | 18 |
| ✅ | `secl.005.001.01` | Margin Report | 171 | 4 | 4 | 7 |
| ✅ | `secl.005.001.02` **latest** | Margin Report | 234 | 9 | 6 | 11 |
| ✅ | `secl.006.001.01` | Default Fund Contribution Report | 118 | 0 | 2 | 6 |
| ✅ | `secl.006.001.02` **latest** | Default Fund Contribution Report | 110 | 0 | 2 | 6 |
| ✅ | `secl.007.001.02` | Buy In Notification | 182 | 5 | 3 | 4 |
| ✅ | `secl.007.001.03` **latest** | Buy In Notification | 200 | 5 | 3 | 6 |
| ✅ | `secl.008.001.02` | Buy In Response | 189 | 4 | 3 | 3 |
| ✅ | `secl.008.001.03` **latest** | Buy In Response | 205 | 4 | 3 | 5 |
| ✅ | `secl.009.001.02` | Buy In Confirmation | 219 | 4 | 3 | 3 |
| ✅ | `secl.009.001.03` **latest** | Buy In Confirmation | 235 | 4 | 3 | 5 |
| ✅ | `secl.010.001.03` | Settlement Obligation Report | 645 | 5 | 3 | 12 |
| ✅ | `secl.010.001.04` **latest** | Settlement Obligation Report | 680 | 5 | 7 | 12 |

[All areas](../MessageCoverage.md)
