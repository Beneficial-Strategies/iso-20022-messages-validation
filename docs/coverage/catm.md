# catm: ATM Card Transactions

84 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `catm.001.001.01` | Status Report | 224 | 0 | 0 | 0 |
| ✅ | `catm.001.001.02` | Status Report | 311 | 0 | 0 | 0 |
| ✅ | `catm.001.001.03` | Status Report | 313 | 0 | 0 | 0 |
| ✅ | `catm.001.001.04` | Status Report | 382 | 0 | 0 | 0 |
| ✅ | `catm.001.001.05` | Status Report | 574 | 0 | 0 | 0 |
| ✅ | `catm.001.001.06` | Status Report | 583 | 0 | 0 | 0 |
| ✅ | `catm.001.001.07` | Status Report | 818 | 0 | 0 | 0 |
| ✅ | `catm.001.001.08` | Status Report | 837 | 0 | 0 | 0 |
| ✅ | `catm.001.001.09` | Status Report | 1,080 | 0 | 0 | 0 |
| ✅ | `catm.001.001.10` | Status Report | 2,734 | 0 | 1 | 0 |
| ✅ | `catm.001.001.11` | Status Report | 2,713 | 0 | 1 | 0 |
| ✅ | `catm.001.001.12` | Status Report | 2,613 | 0 | 1 | 0 |
| ✅ | `catm.001.001.13` | Status Report | 3,203 | 0 | 1 | 0 |
| ✅ | `catm.001.001.14` | Status Report | 4,396 | 4 | 8 | 0 |
| ✅ | `catm.001.001.15` **latest** | Status Report | 4,405 | 4 | 8 | 0 |
| ✅ | `catm.002.001.01` | Management Plan Replacement | 217 | 0 | 0 | 0 |
| ✅ | `catm.002.001.02` | Management Plan Replacement | 220 | 0 | 0 | 0 |
| ✅ | `catm.002.001.03` | Management Plan Replacement | 217 | 0 | 0 | 0 |
| ✅ | `catm.002.001.04` | Management Plan Replacement | 454 | 0 | 0 | 0 |
| ✅ | `catm.002.001.05` | Management Plan Replacement | 466 | 0 | 0 | 0 |
| ✅ | `catm.002.001.06` | Management Plan Replacement | 466 | 0 | 0 | 0 |
| ✅ | `catm.002.001.07` | Management Plan Replacement | 407 | 0 | 0 | 0 |
| ✅ | `catm.002.001.08` | Management Plan Replacement | 451 | 0 | 0 | 0 |
| ✅ | `catm.002.001.09` | Management Plan Replacement | 2,815 | 0 | 1 | 0 |
| ✅ | `catm.002.001.10` | Management Plan Replacement | 2,788 | 0 | 1 | 0 |
| ✅ | `catm.002.001.11` | Management Plan Replacement | 2,673 | 0 | 1 | 0 |
| ✅ | `catm.002.001.12` | Management Plan Replacement | 2,912 | 0 | 1 | 0 |
| ✅ | `catm.002.001.13` | Management Plan Replacement | 4,104 | 4 | 8 | 0 |
| ✅ | `catm.002.001.14` **latest** | Management Plan Replacement | 4,462 | 4 | 8 | 0 |
| ✅ | `catm.003.001.01` | Acceptor Configuration Update | 395 | 0 | 0 | 0 |
| ✅ | `catm.003.001.02` | Acceptor Configuration Update | 413 | 0 | 0 | 0 |
| ✅ | `catm.003.001.03` | Acceptor Configuration Update | 426 | 0 | 0 | 0 |
| ✅ | `catm.003.001.04` | Acceptor Configuration Update | 532 | 0 | 0 | 0 |
| ✅ | `catm.003.001.05` | Acceptor Configuration Update | 574 | 0 | 0 | 0 |
| ✅ | `catm.003.001.06` | Acceptor Configuration Update | 571 | 0 | 0 | 0 |
| ✅ | `catm.003.001.07` | Acceptor Configuration Update | 655 | 0 | 0 | 0 |
| ✅ | `catm.003.001.08` | Acceptor Configuration Update | 660 | 0 | 0 | 0 |
| ✅ | `catm.003.001.09` | Acceptor Configuration Update | 901 | 0 | 0 | 0 |
| ✅ | `catm.003.001.10` | Acceptor Configuration Update | 940 | 0 | 0 | 0 |
| ✅ | `catm.003.001.11` | Acceptor Configuration Update | 938 | 0 | 0 | 0 |
| ✅ | `catm.003.001.12` | Acceptor Configuration Update | 906 | 0 | 0 | 0 |
| ✅ | `catm.003.001.13` | Acceptor Configuration Update | 1,098 | 0 | 0 | 0 |
| ✅ | `catm.003.001.14` | Acceptor Configuration Update | 1,100 | 0 | 1 | 0 |
| ✅ | `catm.003.001.15` **latest** | Acceptor Configuration Update | 1,459 | 0 | 1 | 0 |
| ✅ | `catm.004.001.01` | Terminal Management Rejection | 23 | 0 | 0 | 0 |
| ✅ | `catm.004.001.02` | Terminal Management Rejection | 23 | 0 | 0 | 0 |
| ✅ | `catm.004.001.03` | Terminal Management Rejection | 25 | 0 | 0 | 0 |
| ✅ | `catm.004.001.04` | Terminal Management Rejection | 36 | 0 | 0 | 0 |
| ✅ | `catm.004.001.05` **latest** | Terminal Management Rejection | 82 | 0 | 0 | 0 |
| ✅ | `catm.005.001.01` | Maintenance Delegation Request | 789 | 0 | 0 | 0 |
| ✅ | `catm.005.001.02` | Maintenance Delegation Request | 845 | 0 | 0 | 0 |
| ✅ | `catm.005.001.03` | Maintenance Delegation Request | 842 | 0 | 0 | 0 |
| ✅ | `catm.005.001.04` | Maintenance Delegation Request | 939 | 0 | 0 | 0 |
| ✅ | `catm.005.001.05` | Maintenance Delegation Request | 944 | 0 | 0 | 0 |
| ✅ | `catm.005.001.06` | Maintenance Delegation Request | 1,192 | 0 | 0 | 0 |
| ✅ | `catm.005.001.07` | Maintenance Delegation Request | 3,596 | 0 | 1 | 0 |
| ✅ | `catm.005.001.08` | Maintenance Delegation Request | 3,568 | 0 | 1 | 0 |
| ✅ | `catm.005.001.09` | Maintenance Delegation Request | 3,433 | 0 | 1 | 0 |
| ✅ | `catm.005.001.10` | Maintenance Delegation Request | 3,861 | 0 | 1 | 0 |
| ✅ | `catm.005.001.11` | Maintenance Delegation Request | 5,055 | 4 | 10 | 0 |
| ✅ | `catm.005.001.12` **latest** | Maintenance Delegation Request | 6,127 | 4 | 10 | 0 |
| ✅ | `catm.006.001.01` | Maintenance Delegation Response | 404 | 0 | 0 | 0 |
| ✅ | `catm.006.001.02` | Maintenance Delegation Response | 416 | 0 | 0 | 0 |
| ✅ | `catm.006.001.03` | Maintenance Delegation Response | 344 | 0 | 0 | 0 |
| ✅ | `catm.006.001.04` | Maintenance Delegation Response | 395 | 0 | 0 | 0 |
| ✅ | `catm.006.001.05` | Maintenance Delegation Response | 391 | 0 | 0 | 0 |
| ✅ | `catm.006.001.06` | Maintenance Delegation Response | 388 | 0 | 0 | 0 |
| ✅ | `catm.006.001.07` | Maintenance Delegation Response | 372 | 0 | 0 | 0 |
| ✅ | `catm.006.001.08` **latest** | Maintenance Delegation Response | 381 | 0 | 0 | 0 |
| ✅ | `catm.007.001.01` | Certificate Management Request | 180 | 0 | 0 | 0 |
| ✅ | `catm.007.001.02` | Certificate Management Request | 180 | 0 | 0 | 0 |
| ✅ | `catm.007.001.03` | Certificate Management Request | 231 | 0 | 0 | 0 |
| ✅ | `catm.007.001.04` | Certificate Management Request | 229 | 0 | 0 | 0 |
| ✅ | `catm.007.001.05` | Certificate Management Request | 228 | 0 | 0 | 0 |
| ✅ | `catm.007.001.06` | Certificate Management Request | 225 | 0 | 0 | 0 |
| ✅ | `catm.007.001.07` | Certificate Management Request | 228 | 0 | 0 | 0 |
| ✅ | `catm.007.001.08` **latest** | Certificate Management Request | 244 | 0 | 0 | 0 |
| ✅ | `catm.008.001.01` | Certificate Management Response | 159 | 0 | 0 | 0 |
| ✅ | `catm.008.001.02` | Certificate Management Response | 159 | 0 | 0 | 0 |
| ✅ | `catm.008.001.03` | Certificate Management Response | 210 | 0 | 0 | 0 |
| ✅ | `catm.008.001.04` | Certificate Management Response | 208 | 0 | 0 | 0 |
| ✅ | `catm.008.001.05` | Certificate Management Response | 207 | 0 | 0 | 0 |
| ✅ | `catm.008.001.06` | Certificate Management Response | 203 | 0 | 0 | 0 |
| ✅ | `catm.008.001.07` **latest** | Certificate Management Response | 206 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
