# tsrv

19 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `tsrv.001.001.01` **latest** | Undertaking Issuance | 1,168 | 34 | 5 | 0 |
| ✅ | `tsrv.002.001.01` **latest** | Undertaking Issuance Advice | 1,420 | 28 | 2 | 0 |
| ✅ | `tsrv.003.001.01` **latest** | Undertaking Issuance Notification | 1,333 | 34 | 5 | 0 |
| ✅ | `tsrv.004.001.01` **latest** | Undertaking Amendment Request | 420 | 13 | 0 | 0 |
| ✅ | `tsrv.005.001.01` **latest** | Undertaking Amendment | 561 | 14 | 0 | 0 |
| ✅ | `tsrv.006.001.01` **latest** | Undertaking Amendment Advice | 817 | 14 | 0 | 0 |
| ✅ | `tsrv.007.001.01` **latest** | Undertaking Amendment Notification | 613 | 14 | 0 | 0 |
| ✅ | `tsrv.008.001.01` **latest** | Undertaking Amendment Response | 104 | 0 | 0 | 0 |
| ✅ | `tsrv.009.001.01` **latest** | Undertaking Amendment Response Notification | 156 | 0 | 0 | 0 |
| ✅ | `tsrv.010.001.01` **latest** | Undertaking Non Extension Request | 146 | 0 | 0 | 0 |
| ✅ | `tsrv.011.001.01` **latest** | Undertaking Non Extension Notification | 145 | 0 | 0 | 0 |
| ✅ | `tsrv.012.001.01` **latest** | Undertaking Termination Notification | 182 | 0 | 0 | 0 |
| ✅ | `tsrv.013.001.01` **latest** | Undertaking Demand | 343 | 2 | 0 | 0 |
| ✅ | `tsrv.014.001.01` **latest** | Extend Or Pay Request | 195 | 0 | 0 | 0 |
| ✅ | `tsrv.015.001.01` **latest** | Extend Or Pay Response | 108 | 0 | 0 | 0 |
| ✅ | `tsrv.016.001.01` **latest** | Demand Refusal Notification | 122 | 0 | 0 | 0 |
| ✅ | `tsrv.017.001.01` **latest** | Demand Withdrawal Notification | 110 | 0 | 0 | 0 |
| ✅ | `tsrv.018.001.01` **latest** | Trade Status Report | 291 | 1 | 0 | 0 |
| ✅ | `tsrv.019.001.01` **latest** | Undertaking Status Report | 467 | 1 | 0 | 0 |

[All areas](../MessageCoverage.md)
