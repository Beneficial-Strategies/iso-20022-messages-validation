# semt: Securities Management

206 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `semt.001.001.01` | Securities Message Rejection | 125 | 0 | 1 | 0 |
| ✅ | `semt.001.001.02` | Securities Message Rejection | 98 | 0 | 1 | 0 |
| ✅ | `semt.001.001.03` | Securities Message Rejection | 99 | 0 | 0 | 0 |
| ✅ | `semt.001.001.04` **latest** | Securities Message Rejection | 142 | 0 | 0 | 0 |
| ✅ | `semt.002.001.01` | Custody Statement Of Holdings | 1,204 | 8 | 7 | 0 |
| ✅ | `semt.002.001.02` | Custody Statement Of Holdings | 1,212 | 11 | 7 | 0 |
| ✅ | `semt.002.001.03` | Securities Balance Custody Report | 2,790 | 79 | 38 | 0 |
| ✅ | `semt.002.001.04` | Securities Balance Custody Report | 2,747 | 95 | 44 | 0 |
| ✅ | `semt.002.001.05` | Securities Balance Custody Report | 2,609 | 95 | 36 | 0 |
| ✅ | `semt.002.001.06` | Securities Balance Custody Report | 2,897 | 111 | 36 | 0 |
| ✅ | `semt.002.001.07` | Securities Balance Custody Report | 2,897 | 111 | 36 | 0 |
| ✅ | `semt.002.001.08` | Securities Balance Custody Report | 2,943 | 111 | 36 | 0 |
| ✅ | `semt.002.001.09` | Securities Balance Custody Report | 2,939 | 61 | 28 | 0 |
| ✅ | `semt.002.001.10` | Securities Balance Custody Report | 2,940 | 61 | 28 | 0 |
| ✅ | `semt.002.001.11` | Securities Balance Custody Report | 3,079 | 67 | 28 | 0 |
| ✅ | `semt.002.001.12` **latest** | Securities Balance Custody Report | 3,105 | 67 | 32 | 0 |
| ✅ | `semt.002.002.09` | Securities Balance Custody Report002 | 2,941 | 61 | 28 | 0 |
| ✅ | `semt.002.002.10` | Securities Balance Custody Report002 | 2,942 | 61 | 28 | 0 |
| ✅ | `semt.002.002.11` **latest** | Securities Balance Custody Report002 | 3,087 | 67 | 28 | 0 |
| ✅ | `semt.003.001.01` | Accounting Statement Of Holdings | 1,094 | 8 | 3 | 0 |
| ✅ | `semt.003.001.02` | Accounting Statement Of Holdings | 1,102 | 11 | 3 | 0 |
| ✅ | `semt.003.001.03` | Securities Balance Accounting Report | 2,484 | 69 | 29 | 0 |
| ✅ | `semt.003.001.04` | Securities Balance Accounting Report | 2,441 | 85 | 35 | 0 |
| ✅ | `semt.003.001.05` | Securities Balance Accounting Report | 2,351 | 85 | 27 | 0 |
| ✅ | `semt.003.001.06` | Securities Balance Accounting Report | 2,423 | 89 | 27 | 0 |
| ✅ | `semt.003.001.07` | Securities Balance Accounting Report | 2,423 | 89 | 27 | 0 |
| ✅ | `semt.003.001.08` | Securities Balance Accounting Report | 2,469 | 89 | 27 | 0 |
| ✅ | `semt.003.001.09` | Securities Balance Accounting Report | 2,453 | 59 | 19 | 0 |
| ✅ | `semt.003.001.10` | Securities Balance Accounting Report | 2,454 | 59 | 19 | 0 |
| ✅ | `semt.003.001.11` | Securities Balance Accounting Report | 2,553 | 65 | 19 | 0 |
| ✅ | `semt.003.001.12` **latest** | Securities Balance Accounting Report | 2,579 | 65 | 23 | 0 |
| ✅ | `semt.003.002.09` | Securities Balance Accounting Report002 | 2,455 | 59 | 19 | 0 |
| ✅ | `semt.003.002.10` | Securities Balance Accounting Report002 | 2,456 | 59 | 19 | 0 |
| ✅ | `semt.003.002.11` **latest** | Securities Balance Accounting Report002 | 2,561 | 65 | 19 | 0 |
| ✅ | `semt.004.001.01` | Custody Statement Of Holdings Cancellation | 1,208 | 8 | 7 | 0 |
| ✅ | `semt.004.001.02` **latest** | Custody Statement Of Holdings Cancellation | 1,210 | 11 | 7 | 0 |
| ✅ | `semt.005.001.01` | Accounting Statement Of Holdings Cancellation | 1,098 | 8 | 3 | 0 |
| ✅ | `semt.005.001.02` **latest** | Accounting Statement Of Holdings Cancellation | 1,100 | 11 | 3 | 0 |
| ✅ | `semt.006.001.01` | Statement Of Investment Fund Transactions | 375 | 5 | 2 | 0 |
| ✅ | `semt.006.001.02` **latest** | Statement Of Investment Fund Transactions | 388 | 6 | 1 | 0 |
| ✅ | `semt.007.001.01` | Statement Of Investment Fund Transactions Cancellation | 380 | 5 | 2 | 0 |
| ✅ | `semt.007.001.02` **latest** | Statement Of Investment Fund Transactions Cancellation | 387 | 6 | 1 | 0 |
| ✅ | `semt.013.001.01` | Intra Position Movement Instruction | 441 | 10 | 5 | 0 |
| ✅ | `semt.013.001.02` | Intra Position Movement Instruction | 414 | 17 | 8 | 0 |
| ✅ | `semt.013.001.03` | Intra Position Movement Instruction | 419 | 19 | 8 | 0 |
| ✅ | `semt.013.001.04` | Intra Position Movement Instruction | 411 | 11 | 4 | 0 |
| ✅ | `semt.013.001.05` | Intra Position Movement Instruction | 411 | 11 | 4 | 0 |
| ✅ | `semt.013.001.06` | Intra Position Movement Instruction | 432 | 14 | 4 | 0 |
| ✅ | `semt.013.001.07` **latest** | Intra Position Movement Instruction | 437 | 14 | 4 | 0 |
| ✅ | `semt.013.002.04` | Intra Position Movement Instruction002 | 435 | 11 | 4 | 0 |
| ✅ | `semt.013.002.05` | Intra Position Movement Instruction002 | 435 | 11 | 4 | 0 |
| ✅ | `semt.013.002.06` **latest** | Intra Position Movement Instruction002 | 458 | 14 | 4 | 0 |
| ✅ | `semt.014.001.01` | Intra Position Movement Status Advice | 235 | 7 | 6 | 0 |
| ✅ | `semt.014.001.02` | Intra Position Movement Status Advice | 188 | 11 | 8 | 0 |
| ✅ | `semt.014.001.03` | Intra Position Movement Status Advice | 191 | 11 | 8 | 0 |
| ✅ | `semt.014.001.04` | Intra Position Movement Status Advice | 186 | 6 | 3 | 0 |
| ✅ | `semt.014.001.05` | Intra Position Movement Status Advice | 187 | 6 | 3 | 0 |
| ✅ | `semt.014.001.06` | Intra Position Movement Status Advice | 187 | 6 | 3 | 0 |
| ✅ | `semt.014.001.07` | Intra Position Movement Status Advice | 199 | 9 | 3 | 0 |
| ✅ | `semt.014.001.08` | Intra Position Movement Status Advice | 201 | 9 | 3 | 0 |
| ✅ | `semt.014.001.09` **latest** | Intra Position Movement Status Advice | 209 | 9 | 3 | 0 |
| ✅ | `semt.014.002.04` | Intra Position Movement Status Advice002 | 203 | 6 | 3 | 0 |
| ✅ | `semt.014.002.05` | Intra Position Movement Status Advice002 | 204 | 6 | 3 | 0 |
| ✅ | `semt.014.002.06` | Intra Position Movement Status Advice002 | 204 | 6 | 3 | 0 |
| ✅ | `semt.014.002.07` **latest** | Intra Position Movement Status Advice002 | 218 | 9 | 3 | 0 |
| ✅ | `semt.015.001.01` | Intra Position Movement Confirmation | 433 | 9 | 5 | 0 |
| ✅ | `semt.015.001.02` | Intra Position Movement Confirmation | 412 | 19 | 8 | 0 |
| ✅ | `semt.015.001.03` | Intra Position Movement Confirmation | 410 | 21 | 8 | 0 |
| ✅ | `semt.015.001.04` | Intra Position Movement Confirmation | 410 | 21 | 8 | 0 |
| ✅ | `semt.015.001.05` | Intra Position Movement Confirmation | 400 | 11 | 4 | 0 |
| ✅ | `semt.015.001.06` | Intra Position Movement Confirmation | 400 | 11 | 4 | 0 |
| ✅ | `semt.015.001.07` | Intra Position Movement Confirmation | 400 | 11 | 4 | 0 |
| ✅ | `semt.015.001.08` | Intra Position Movement Confirmation | 400 | 11 | 4 | 0 |
| ✅ | `semt.015.001.09` | Intra Position Movement Confirmation | 427 | 14 | 4 | 0 |
| ✅ | `semt.015.001.10` **latest** | Intra Position Movement Confirmation | 435 | 14 | 4 | 0 |
| ✅ | `semt.015.002.05` | Intra Position Movement Confirmation002 | 420 | 11 | 4 | 0 |
| ✅ | `semt.015.002.06` | Intra Position Movement Confirmation002 | 420 | 11 | 4 | 0 |
| ✅ | `semt.015.002.07` | Intra Position Movement Confirmation002 | 420 | 11 | 4 | 0 |
| ✅ | `semt.015.002.08` | Intra Position Movement Confirmation002 | 420 | 11 | 4 | 0 |
| ✅ | `semt.015.002.09` **latest** | Intra Position Movement Confirmation002 | 450 | 14 | 4 | 0 |
| ✅ | `semt.016.001.01` | Intra Position Movement Posting Report | 478 | 10 | 5 | 0 |
| ✅ | `semt.016.001.02` | Intra Position Movement Posting Report | 458 | 20 | 8 | 0 |
| ✅ | `semt.016.001.03` | Intra Position Movement Posting Report | 422 | 20 | 6 | 0 |
| ✅ | `semt.016.001.04` | Intra Position Movement Posting Report | 422 | 20 | 6 | 0 |
| ✅ | `semt.016.001.05` | Intra Position Movement Posting Report | 414 | 12 | 4 | 0 |
| ✅ | `semt.016.001.06` | Intra Position Movement Posting Report | 415 | 12 | 4 | 0 |
| ✅ | `semt.016.001.07` | Intra Position Movement Posting Report | 415 | 12 | 4 | 0 |
| ✅ | `semt.016.001.08` | Intra Position Movement Posting Report | 415 | 12 | 4 | 0 |
| ✅ | `semt.016.001.09` | Intra Position Movement Posting Report | 439 | 15 | 4 | 0 |
| ✅ | `semt.016.001.10` **latest** | Intra Position Movement Posting Report | 445 | 15 | 4 | 0 |
| ✅ | `semt.016.002.05` | Intra Position Movement Posting Report002 | 434 | 12 | 4 | 0 |
| ✅ | `semt.016.002.06` | Intra Position Movement Posting Report002 | 435 | 12 | 4 | 0 |
| ✅ | `semt.016.002.07` | Intra Position Movement Posting Report002 | 435 | 12 | 4 | 0 |
| ✅ | `semt.016.002.08` | Intra Position Movement Posting Report002 | 435 | 12 | 4 | 0 |
| ✅ | `semt.016.002.09` **latest** | Intra Position Movement Posting Report002 | 462 | 15 | 4 | 0 |
| ✅ | `semt.017.001.01` | Securities Transaction Posting Report | 1,727 | 61 | 48 | 0 |
| ✅ | `semt.017.001.02` | Securities Transaction Posting Report | 1,682 | 69 | 52 | 0 |
| ✅ | `semt.017.001.03` | Securities Transaction Posting Report | 1,682 | 69 | 52 | 0 |
| ✅ | `semt.017.001.04` | Securities Transaction Posting Report | 1,686 | 69 | 52 | 0 |
| ✅ | `semt.017.001.05` | Securities Transaction Posting Report | 1,688 | 71 | 50 | 0 |
| ✅ | `semt.017.001.06` | Securities Transaction Posting Report | 1,693 | 40 | 19 | 0 |
| ✅ | `semt.017.001.07` | Securities Transaction Posting Report | 1,697 | 40 | 19 | 0 |
| ✅ | `semt.017.001.08` | Securities Transaction Posting Report | 1,697 | 40 | 19 | 0 |
| ✅ | `semt.017.001.09` | Securities Transaction Posting Report | 1,830 | 40 | 19 | 0 |
| ✅ | `semt.017.001.10` | Securities Transaction Posting Report | 1,830 | 40 | 19 | 0 |
| ✅ | `semt.017.001.11` | Securities Transaction Posting Report | 1,830 | 40 | 19 | 0 |
| ✅ | `semt.017.001.12` | Securities Transaction Posting Report | 2,075 | 85 | 19 | 0 |
| ✅ | `semt.017.001.13` | Securities Transaction Posting Report | 2,113 | 85 | 21 | 0 |
| ✅ | `semt.017.001.14` **latest** | Securities Transaction Posting Report | 2,167 | 93 | 23 | 0 |
| ✅ | `semt.017.002.06` | Securities Transaction Posting Report002 | 1,589 | 40 | 19 | 0 |
| ✅ | `semt.017.002.07` | Securities Transaction Posting Report002 | 1,593 | 40 | 19 | 0 |
| ✅ | `semt.017.002.08` | Securities Transaction Posting Report002 | 1,593 | 40 | 19 | 0 |
| ✅ | `semt.017.002.09` | Securities Transaction Posting Report002 | 1,721 | 40 | 19 | 0 |
| ✅ | `semt.017.002.10` | Securities Transaction Posting Report002 | 1,721 | 40 | 19 | 0 |
| ✅ | `semt.017.002.11` | Securities Transaction Posting Report002 | 1,721 | 40 | 19 | 0 |
| ✅ | `semt.017.002.12` **latest** | Securities Transaction Posting Report002 | 2,013 | 85 | 19 | 0 |
| ✅ | `semt.018.001.01` | Securities Transaction Pending Report | 1,841 | 70 | 54 | 0 |
| ✅ | `semt.018.001.02` | Securities Transaction Pending Report | 1,817 | 78 | 58 | 0 |
| ✅ | `semt.018.001.03` | Securities Transaction Pending Report | 1,849 | 78 | 68 | 0 |
| ✅ | `semt.018.001.04` | Securities Transaction Pending Report | 1,853 | 78 | 68 | 0 |
| ✅ | `semt.018.001.05` | Securities Transaction Pending Report | 1,855 | 80 | 66 | 0 |
| ✅ | `semt.018.001.06` | Securities Transaction Pending Report | 1,855 | 80 | 66 | 0 |
| ✅ | `semt.018.001.07` | Securities Transaction Pending Report | 1,854 | 47 | 15 | 0 |
| ✅ | `semt.018.001.08` | Securities Transaction Pending Report | 1,858 | 47 | 15 | 0 |
| ✅ | `semt.018.001.09` | Securities Transaction Pending Report | 1,858 | 47 | 15 | 0 |
| ✅ | `semt.018.001.10` | Securities Transaction Pending Report | 1,858 | 47 | 15 | 0 |
| ✅ | `semt.018.001.11` | Securities Transaction Pending Report | 1,858 | 47 | 15 | 0 |
| ✅ | `semt.018.001.12` | Securities Transaction Pending Report | 1,858 | 47 | 15 | 0 |
| ✅ | `semt.018.001.13` | Securities Transaction Pending Report | 2,104 | 90 | 15 | 0 |
| ✅ | `semt.018.001.14` | Securities Transaction Pending Report | 2,130 | 90 | 15 | 0 |
| ✅ | `semt.018.001.15` **latest** | Securities Transaction Pending Report | 2,202 | 102 | 17 | 0 |
| ✅ | `semt.018.002.07` | Securities Transaction Pending Report002 | 1,780 | 47 | 15 | 0 |
| ✅ | `semt.018.002.08` | Securities Transaction Pending Report002 | 1,784 | 47 | 15 | 0 |
| ✅ | `semt.018.002.09` | Securities Transaction Pending Report002 | 1,784 | 47 | 15 | 0 |
| ✅ | `semt.018.002.10` | Securities Transaction Pending Report002 | 1,784 | 47 | 15 | 0 |
| ✅ | `semt.018.002.11` | Securities Transaction Pending Report002 | 1,784 | 47 | 15 | 0 |
| ✅ | `semt.018.002.12` | Securities Transaction Pending Report002 | 1,784 | 47 | 15 | 0 |
| ✅ | `semt.018.002.13` **latest** | Securities Transaction Pending Report002 | 2,074 | 90 | 15 | 0 |
| ✅ | `semt.019.001.01` | Securities Settlement Transaction Allegement Report | 2,220 | 121 | 46 | 0 |
| ✅ | `semt.019.001.02` | Securities Settlement Transaction Allegement Report | 1,547 | 87 | 47 | 0 |
| ✅ | `semt.019.001.03` | Securities Settlement Transaction Allegement Report | 1,515 | 87 | 45 | 0 |
| ✅ | `semt.019.001.04` | Securities Settlement Transaction Allegement Report | 1,516 | 88 | 44 | 0 |
| ✅ | `semt.019.001.05` | Securities Settlement Transaction Allegement Report | 1,483 | 28 | 30 | 0 |
| ✅ | `semt.019.001.06` | Securities Settlement Transaction Allegement Report | 1,483 | 28 | 30 | 0 |
| ✅ | `semt.019.001.07` | Securities Settlement Transaction Allegement Report | 1,483 | 28 | 30 | 0 |
| ✅ | `semt.019.001.08` | Securities Settlement Transaction Allegement Report | 1,483 | 28 | 30 | 0 |
| ✅ | `semt.019.001.09` | Securities Settlement Transaction Allegement Report | 1,483 | 28 | 30 | 0 |
| ✅ | `semt.019.001.10` | Securities Settlement Transaction Allegement Report | 1,602 | 51 | 30 | 0 |
| ✅ | `semt.019.001.11` | Securities Settlement Transaction Allegement Report | 1,624 | 51 | 30 | 0 |
| ✅ | `semt.019.001.12` **latest** | Securities Settlement Transaction Allegement Report | 1,656 | 55 | 31 | 0 |
| ✅ | `semt.019.002.05` | Securities Settlement Transaction Allegement Report002 | 1,445 | 28 | 30 | 0 |
| ✅ | `semt.019.002.06` | Securities Settlement Transaction Allegement Report002 | 1,445 | 28 | 30 | 0 |
| ✅ | `semt.019.002.07` | Securities Settlement Transaction Allegement Report002 | 1,445 | 28 | 30 | 0 |
| ✅ | `semt.019.002.08` | Securities Settlement Transaction Allegement Report002 | 1,445 | 28 | 30 | 0 |
| ✅ | `semt.019.002.09` | Securities Settlement Transaction Allegement Report002 | 1,445 | 28 | 30 | 0 |
| ✅ | `semt.019.002.10` **latest** | Securities Settlement Transaction Allegement Report002 | 1,587 | 51 | 30 | 0 |
| ✅ | `semt.020.001.01` | Securities Message Cancellation Advice | 102 | 3 | 1 | 0 |
| ✅ | `semt.020.001.02` | Securities Message Cancellation Advice | 66 | 2 | 2 | 0 |
| ✅ | `semt.020.001.03` | Securities Message Cancellation Advice | 66 | 2 | 2 | 0 |
| ✅ | `semt.020.001.04` | Securities Message Cancellation Advice | 68 | 2 | 2 | 0 |
| ✅ | `semt.020.001.05` | Securities Message Cancellation Advice | 68 | 0 | 1 | 0 |
| ✅ | `semt.020.001.06` | Securities Message Cancellation Advice | 74 | 0 | 1 | 0 |
| ✅ | `semt.020.001.07` **latest** | Securities Message Cancellation Advice | 84 | 3 | 1 | 0 |
| ✅ | `semt.020.002.05` | Securities Message Cancellation Advice002 | 84 | 0 | 1 | 0 |
| ✅ | `semt.020.002.06` | Securities Message Cancellation Advice002 | 90 | 0 | 1 | 0 |
| ✅ | `semt.020.002.07` **latest** | Securities Message Cancellation Advice002 | 105 | 3 | 1 | 0 |
| ✅ | `semt.021.001.01` | Securities Statement Query | 391 | 2 | 3 | 0 |
| ✅ | `semt.021.001.02` | Securities Statement Query | 343 | 6 | 5 | 0 |
| ✅ | `semt.021.001.03` | Securities Statement Query | 343 | 6 | 5 | 0 |
| ✅ | `semt.021.001.04` | Securities Statement Query | 343 | 6 | 5 | 0 |
| ✅ | `semt.021.001.05` | Securities Statement Query | 343 | 6 | 5 | 0 |
| ✅ | `semt.021.001.06` | Securities Statement Query | 343 | 4 | 4 | 0 |
| ✅ | `semt.021.001.07` | Securities Statement Query | 343 | 4 | 4 | 0 |
| ✅ | `semt.021.001.08` | Securities Statement Query | 353 | 7 | 4 | 0 |
| ✅ | `semt.021.001.09` **latest** | Securities Statement Query | 356 | 7 | 4 | 0 |
| ✅ | `semt.021.002.06` | Securities Statement Query002 | 348 | 4 | 4 | 0 |
| ✅ | `semt.021.002.07` | Securities Statement Query002 | 348 | 4 | 4 | 0 |
| ✅ | `semt.021.002.08` **latest** | Securities Statement Query002 | 360 | 7 | 4 | 0 |
| ✅ | `semt.022.001.01` | Securities Settlement Transaction Audit Trail Report | 471 | 11 | 20 | 0 |
| ✅ | `semt.022.001.02` | Securities Settlement Transaction Audit Trail Report | 471 | 11 | 20 | 0 |
| ✅ | `semt.022.001.03` | Securities Settlement Transaction Audit Trail Report | 469 | 7 | 2 | 0 |
| ✅ | `semt.022.001.04` | Securities Settlement Transaction Audit Trail Report | 469 | 7 | 2 | 0 |
| ✅ | `semt.022.001.05` | Securities Settlement Transaction Audit Trail Report | 478 | 10 | 2 | 0 |
| ✅ | `semt.022.001.06` | Securities Settlement Transaction Audit Trail Report | 485 | 10 | 2 | 0 |
| ✅ | `semt.022.001.07` **latest** | Securities Settlement Transaction Audit Trail Report | 496 | 12 | 2 | 0 |
| ✅ | `semt.022.002.03` | Securities Settlement Transaction Audit Trail Report002 | 513 | 7 | 2 | 0 |
| ✅ | `semt.022.002.04` | Securities Settlement Transaction Audit Trail Report002 | 513 | 7 | 2 | 0 |
| ✅ | `semt.022.002.05` **latest** | Securities Settlement Transaction Audit Trail Report002 | 524 | 10 | 2 | 0 |
| ✅ | `semt.023.001.01` | Securities End Of Process Report | 696 | 1 | 16 | 0 |
| ✅ | `semt.023.001.02` **latest** | Securities End Of Process Report | 696 | 1 | 16 | 0 |
| ✅ | `semt.024.001.01` **latest** | Total Portfolio Valuation Report | 254 | 4 | 6 | 0 |
| ✅ | `semt.025.001.01` **latest** | Securities Account Position Query | 176 | 7 | 3 | 0 |
| ✅ | `semt.026.001.01` **latest** | Securities Settlement Transaction Query | 1,194 | 17 | 2 | 0 |
| ✅ | `semt.027.001.01` **latest** | Securities Settlement Transaction Query Response | 1,480 | 35 | 14 | 0 |
| ✅ | `semt.028.001.01` **latest** | Intra Position Movement Query | 590 | 6 | 2 | 0 |
| ✅ | `semt.029.001.01` **latest** | Intra Position Movement Query Response | 829 | 22 | 6 | 0 |
| ✅ | `semt.030.001.01` **latest** | Securities Settlement Conditions Modification Request Query | 145 | 0 | 1 | 0 |
| ✅ | `semt.031.001.01` **latest** | Securities Settlement Conditions Modification Request Report | 990 | 26 | 5 | 0 |
| ✅ | `semt.032.001.01` **latest** | Securities Transaction Cancellation Request Query | 145 | 0 | 1 | 0 |
| ✅ | `semt.033.001.01` **latest** | Securities Transaction Cancellation Request Report | 888 | 24 | 3 | 0 |
| ✅ | `semt.034.001.01` **latest** | Intra Position Movement Pending Report | 742 | 17 | 5 | 0 |
| ✅ | `semt.040.001.01` **latest** | Securities Account Position Response | 2,934 | 64 | 28 | 0 |
| ✅ | `semt.041.001.01` | Securities Balance Transparency Report | 3,057 | 85 | 58 | 0 |
| ✅ | `semt.041.001.02` **latest** | Securities Balance Transparency Report | 3,073 | 86 | 59 | 0 |
| ✅ | `semt.042.001.01` **latest** | Securities Balance Transparency Report Status Advice | 149 | 8 | 3 | 0 |
| ✅ | `semt.044.001.01` **latest** | Securities Transaction Penalties Report | 676 | 6 | 3 | 0 |

[All areas](../MessageCoverage.md)
