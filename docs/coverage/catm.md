# catm: ATM Card Transactions

84 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `catm.001.001.01` | Status Report | 197 | 0 | 0 | 27 |
| ✅ | `catm.001.001.02` | Status Report | 271 | 0 | 0 | 40 |
| ✅ | `catm.001.001.03` | Status Report | 276 | 0 | 0 | 37 |
| ✅ | `catm.001.001.04` | Status Report | 342 | 0 | 0 | 40 |
| ✅ | `catm.001.001.05` | Status Report | 512 | 0 | 0 | 62 |
| ✅ | `catm.001.001.06` | Status Report | 521 | 0 | 0 | 62 |
| ✅ | `catm.001.001.07` | Status Report | 726 | 0 | 0 | 92 |
| ✅ | `catm.001.001.08` | Status Report | 744 | 0 | 0 | 93 |
| ✅ | `catm.001.001.09` | Status Report | 964 | 0 | 0 | 116 |
| ✅ | `catm.001.001.10` | Status Report | 2,475 | 0 | 1 | 259 |
| ✅ | `catm.001.001.11` | Status Report | 2,454 | 0 | 1 | 259 |
| ✅ | `catm.001.001.12` | Status Report | 2,353 | 0 | 1 | 260 |
| ✅ | `catm.001.001.13` | Status Report | 2,877 | 0 | 1 | 326 |
| ✅ | `catm.001.001.14` | Status Report | 3,941 | 4 | 8 | 455 |
| ✅ | `catm.001.001.15` **latest** | Status Report | 3,950 | 4 | 8 | 455 |
| ✅ | `catm.002.001.01` | Management Plan Replacement | 192 | 0 | 0 | 25 |
| ✅ | `catm.002.001.02` | Management Plan Replacement | 193 | 0 | 0 | 27 |
| ✅ | `catm.002.001.03` | Management Plan Replacement | 192 | 0 | 0 | 25 |
| ✅ | `catm.002.001.04` | Management Plan Replacement | 404 | 0 | 0 | 50 |
| ✅ | `catm.002.001.05` | Management Plan Replacement | 415 | 0 | 0 | 51 |
| ✅ | `catm.002.001.06` | Management Plan Replacement | 415 | 0 | 0 | 51 |
| ✅ | `catm.002.001.07` | Management Plan Replacement | 363 | 0 | 0 | 44 |
| ✅ | `catm.002.001.08` | Management Plan Replacement | 406 | 0 | 0 | 45 |
| ✅ | `catm.002.001.09` | Management Plan Replacement | 2,535 | 0 | 1 | 280 |
| ✅ | `catm.002.001.10` | Management Plan Replacement | 2,508 | 0 | 1 | 280 |
| ✅ | `catm.002.001.11` | Management Plan Replacement | 2,399 | 0 | 1 | 274 |
| ✅ | `catm.002.001.12` | Management Plan Replacement | 2,616 | 0 | 1 | 296 |
| ✅ | `catm.002.001.13` | Management Plan Replacement | 3,679 | 4 | 8 | 425 |
| ✅ | `catm.002.001.14` **latest** | Management Plan Replacement | 3,994 | 4 | 8 | 468 |
| ✅ | `catm.003.001.01` | Acceptor Configuration Update | 359 | 0 | 0 | 36 |
| ✅ | `catm.003.001.02` | Acceptor Configuration Update | 373 | 0 | 0 | 40 |
| ✅ | `catm.003.001.03` | Acceptor Configuration Update | 388 | 0 | 0 | 38 |
| ✅ | `catm.003.001.04` | Acceptor Configuration Update | 489 | 0 | 0 | 43 |
| ✅ | `catm.003.001.05` | Acceptor Configuration Update | 521 | 0 | 0 | 53 |
| ✅ | `catm.003.001.06` | Acceptor Configuration Update | 518 | 0 | 0 | 53 |
| ✅ | `catm.003.001.07` | Acceptor Configuration Update | 593 | 0 | 0 | 62 |
| ✅ | `catm.003.001.08` | Acceptor Configuration Update | 598 | 0 | 0 | 62 |
| ✅ | `catm.003.001.09` | Acceptor Configuration Update | 816 | 0 | 0 | 85 |
| ✅ | `catm.003.001.10` | Acceptor Configuration Update | 857 | 0 | 0 | 83 |
| ✅ | `catm.003.001.11` | Acceptor Configuration Update | 855 | 0 | 0 | 83 |
| ✅ | `catm.003.001.12` | Acceptor Configuration Update | 823 | 0 | 0 | 83 |
| ✅ | `catm.003.001.13` | Acceptor Configuration Update | 993 | 0 | 0 | 105 |
| ✅ | `catm.003.001.14` | Acceptor Configuration Update | 995 | 0 | 1 | 105 |
| ✅ | `catm.003.001.15` **latest** | Acceptor Configuration Update | 1,311 | 0 | 1 | 148 |
| ✅ | `catm.004.001.01` | Terminal Management Rejection | 22 | 0 | 0 | 1 |
| ✅ | `catm.004.001.02` | Terminal Management Rejection | 22 | 0 | 0 | 1 |
| ✅ | `catm.004.001.03` | Terminal Management Rejection | 24 | 0 | 0 | 1 |
| ✅ | `catm.004.001.04` | Terminal Management Rejection | 34 | 0 | 0 | 2 |
| ✅ | `catm.004.001.05` **latest** | Terminal Management Rejection | 79 | 0 | 0 | 3 |
| ✅ | `catm.005.001.01` | Maintenance Delegation Request | 717 | 0 | 0 | 72 |
| ✅ | `catm.005.001.02` | Maintenance Delegation Request | 762 | 0 | 0 | 83 |
| ✅ | `catm.005.001.03` | Maintenance Delegation Request | 759 | 0 | 0 | 83 |
| ✅ | `catm.005.001.04` | Maintenance Delegation Request | 846 | 0 | 0 | 93 |
| ✅ | `catm.005.001.05` | Maintenance Delegation Request | 851 | 0 | 0 | 93 |
| ✅ | `catm.005.001.06` | Maintenance Delegation Request | 1,076 | 0 | 0 | 116 |
| ✅ | `catm.005.001.07` | Maintenance Delegation Request | 3,246 | 0 | 1 | 350 |
| ✅ | `catm.005.001.08` | Maintenance Delegation Request | 3,218 | 0 | 1 | 350 |
| ✅ | `catm.005.001.09` | Maintenance Delegation Request | 3,089 | 0 | 1 | 344 |
| ✅ | `catm.005.001.10` | Maintenance Delegation Request | 3,473 | 0 | 1 | 388 |
| ✅ | `catm.005.001.11` | Maintenance Delegation Request | 4,538 | 4 | 10 | 517 |
| ✅ | `catm.005.001.12` **latest** | Maintenance Delegation Request | 5,481 | 4 | 10 | 646 |
| ✅ | `catm.006.001.01` | Maintenance Delegation Response | 359 | 0 | 0 | 45 |
| ✅ | `catm.006.001.02` | Maintenance Delegation Response | 369 | 0 | 0 | 47 |
| ✅ | `catm.006.001.03` | Maintenance Delegation Response | 305 | 0 | 0 | 39 |
| ✅ | `catm.006.001.04` | Maintenance Delegation Response | 355 | 0 | 0 | 40 |
| ✅ | `catm.006.001.05` | Maintenance Delegation Response | 353 | 0 | 0 | 38 |
| ✅ | `catm.006.001.06` | Maintenance Delegation Response | 350 | 0 | 0 | 38 |
| ✅ | `catm.006.001.07` | Maintenance Delegation Response | 334 | 0 | 0 | 38 |
| ✅ | `catm.006.001.08` **latest** | Maintenance Delegation Response | 343 | 0 | 0 | 38 |
| ✅ | `catm.007.001.01` | Certificate Management Request | 162 | 0 | 0 | 18 |
| ✅ | `catm.007.001.02` | Certificate Management Request | 162 | 0 | 0 | 18 |
| ✅ | `catm.007.001.03` | Certificate Management Request | 212 | 0 | 0 | 19 |
| ✅ | `catm.007.001.04` | Certificate Management Request | 211 | 0 | 0 | 18 |
| ✅ | `catm.007.001.05` | Certificate Management Request | 210 | 0 | 0 | 18 |
| ✅ | `catm.007.001.06` | Certificate Management Request | 207 | 0 | 0 | 18 |
| ✅ | `catm.007.001.07` | Certificate Management Request | 210 | 0 | 0 | 18 |
| ✅ | `catm.007.001.08` **latest** | Certificate Management Request | 222 | 0 | 0 | 22 |
| ✅ | `catm.008.001.01` | Certificate Management Response | 142 | 0 | 0 | 17 |
| ✅ | `catm.008.001.02` | Certificate Management Response | 142 | 0 | 0 | 17 |
| ✅ | `catm.008.001.03` | Certificate Management Response | 192 | 0 | 0 | 18 |
| ✅ | `catm.008.001.04` | Certificate Management Response | 191 | 0 | 0 | 17 |
| ✅ | `catm.008.001.05` | Certificate Management Response | 190 | 0 | 0 | 17 |
| ✅ | `catm.008.001.06` | Certificate Management Response | 186 | 0 | 0 | 17 |
| ✅ | `catm.008.001.07` **latest** | Certificate Management Response | 189 | 0 | 0 | 17 |

[All areas](../MessageCoverage.md)
