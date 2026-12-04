# semt: Securities Management

206 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `semt.001.001.01` | Securities Message Rejection | 124 | 0 | 1 | 1 |
| ✅ | `semt.001.001.02` | Securities Message Rejection | 97 | 0 | 1 | 1 |
| ✅ | `semt.001.001.03` | Securities Message Rejection | 98 | 0 | 0 | 1 |
| ✅ | `semt.001.001.04` **latest** | Securities Message Rejection | 141 | 0 | 0 | 1 |
| ✅ | `semt.002.001.01` | Custody Statement Of Holdings | 1,175 | 8 | 7 | 29 |
| ✅ | `semt.002.001.02` | Custody Statement Of Holdings | 1,183 | 11 | 7 | 29 |
| ✅ | `semt.002.001.03` | Securities Balance Custody Report | 2,684 | 79 | 38 | 106 |
| ✅ | `semt.002.001.04` | Securities Balance Custody Report | 2,637 | 95 | 44 | 110 |
| ✅ | `semt.002.001.05` | Securities Balance Custody Report | 2,505 | 95 | 36 | 104 |
| ✅ | `semt.002.001.06` | Securities Balance Custody Report | 2,793 | 111 | 36 | 104 |
| ✅ | `semt.002.001.07` | Securities Balance Custody Report | 2,793 | 111 | 36 | 104 |
| ✅ | `semt.002.001.08` | Securities Balance Custody Report | 2,833 | 111 | 36 | 110 |
| ✅ | `semt.002.001.09` | Securities Balance Custody Report | 2,829 | 61 | 28 | 110 |
| ✅ | `semt.002.001.10` | Securities Balance Custody Report | 2,830 | 61 | 28 | 110 |
| ✅ | `semt.002.001.11` | Securities Balance Custody Report | 2,967 | 67 | 28 | 112 |
| ✅ | `semt.002.001.12` **latest** | Securities Balance Custody Report | 2,993 | 67 | 32 | 112 |
| ✅ | `semt.002.002.09` | Securities Balance Custody Report002 | 2,831 | 61 | 28 | 110 |
| ✅ | `semt.002.002.10` | Securities Balance Custody Report002 | 2,832 | 61 | 28 | 110 |
| ✅ | `semt.002.002.11` **latest** | Securities Balance Custody Report002 | 2,975 | 67 | 28 | 112 |
| ✅ | `semt.003.001.01` | Accounting Statement Of Holdings | 1,065 | 8 | 3 | 29 |
| ✅ | `semt.003.001.02` | Accounting Statement Of Holdings | 1,073 | 11 | 3 | 29 |
| ✅ | `semt.003.001.03` | Securities Balance Accounting Report | 2,402 | 69 | 29 | 82 |
| ✅ | `semt.003.001.04` | Securities Balance Accounting Report | 2,355 | 85 | 35 | 86 |
| ✅ | `semt.003.001.05` | Securities Balance Accounting Report | 2,271 | 85 | 27 | 80 |
| ✅ | `semt.003.001.06` | Securities Balance Accounting Report | 2,343 | 89 | 27 | 80 |
| ✅ | `semt.003.001.07` | Securities Balance Accounting Report | 2,343 | 89 | 27 | 80 |
| ✅ | `semt.003.001.08` | Securities Balance Accounting Report | 2,383 | 89 | 27 | 86 |
| ✅ | `semt.003.001.09` | Securities Balance Accounting Report | 2,367 | 59 | 19 | 86 |
| ✅ | `semt.003.001.10` | Securities Balance Accounting Report | 2,368 | 59 | 19 | 86 |
| ✅ | `semt.003.001.11` | Securities Balance Accounting Report | 2,465 | 65 | 19 | 88 |
| ✅ | `semt.003.001.12` **latest** | Securities Balance Accounting Report | 2,491 | 65 | 23 | 88 |
| ✅ | `semt.003.002.09` | Securities Balance Accounting Report002 | 2,369 | 59 | 19 | 86 |
| ✅ | `semt.003.002.10` | Securities Balance Accounting Report002 | 2,370 | 59 | 19 | 86 |
| ✅ | `semt.003.002.11` **latest** | Securities Balance Accounting Report002 | 2,473 | 65 | 19 | 88 |
| ✅ | `semt.004.001.01` | Custody Statement Of Holdings Cancellation | 1,179 | 8 | 7 | 29 |
| ✅ | `semt.004.001.02` **latest** | Custody Statement Of Holdings Cancellation | 1,181 | 11 | 7 | 29 |
| ✅ | `semt.005.001.01` | Accounting Statement Of Holdings Cancellation | 1,069 | 8 | 3 | 29 |
| ✅ | `semt.005.001.02` **latest** | Accounting Statement Of Holdings Cancellation | 1,071 | 11 | 3 | 29 |
| ✅ | `semt.006.001.01` | Statement Of Investment Fund Transactions | 365 | 5 | 2 | 10 |
| ✅ | `semt.006.001.02` **latest** | Statement Of Investment Fund Transactions | 378 | 6 | 1 | 10 |
| ✅ | `semt.007.001.01` | Statement Of Investment Fund Transactions Cancellation | 370 | 5 | 2 | 10 |
| ✅ | `semt.007.001.02` **latest** | Statement Of Investment Fund Transactions Cancellation | 377 | 6 | 1 | 10 |
| ✅ | `semt.013.001.01` | Intra Position Movement Instruction | 421 | 10 | 5 | 20 |
| ✅ | `semt.013.001.02` | Intra Position Movement Instruction | 392 | 17 | 8 | 22 |
| ✅ | `semt.013.001.03` | Intra Position Movement Instruction | 399 | 19 | 8 | 20 |
| ✅ | `semt.013.001.04` | Intra Position Movement Instruction | 391 | 11 | 4 | 20 |
| ✅ | `semt.013.001.05` | Intra Position Movement Instruction | 391 | 11 | 4 | 20 |
| ✅ | `semt.013.001.06` | Intra Position Movement Instruction | 412 | 14 | 4 | 20 |
| ✅ | `semt.013.001.07` **latest** | Intra Position Movement Instruction | 417 | 14 | 4 | 20 |
| ✅ | `semt.013.002.04` | Intra Position Movement Instruction002 | 415 | 11 | 4 | 20 |
| ✅ | `semt.013.002.05` | Intra Position Movement Instruction002 | 415 | 11 | 4 | 20 |
| ✅ | `semt.013.002.06` **latest** | Intra Position Movement Instruction002 | 438 | 14 | 4 | 20 |
| ✅ | `semt.014.001.01` | Intra Position Movement Status Advice | 221 | 7 | 6 | 14 |
| ✅ | `semt.014.001.02` | Intra Position Movement Status Advice | 173 | 11 | 8 | 15 |
| ✅ | `semt.014.001.03` | Intra Position Movement Status Advice | 176 | 11 | 8 | 15 |
| ✅ | `semt.014.001.04` | Intra Position Movement Status Advice | 171 | 6 | 3 | 15 |
| ✅ | `semt.014.001.05` | Intra Position Movement Status Advice | 172 | 6 | 3 | 15 |
| ✅ | `semt.014.001.06` | Intra Position Movement Status Advice | 172 | 6 | 3 | 15 |
| ✅ | `semt.014.001.07` | Intra Position Movement Status Advice | 184 | 9 | 3 | 15 |
| ✅ | `semt.014.001.08` | Intra Position Movement Status Advice | 186 | 9 | 3 | 15 |
| ✅ | `semt.014.001.09` **latest** | Intra Position Movement Status Advice | 194 | 9 | 3 | 15 |
| ✅ | `semt.014.002.04` | Intra Position Movement Status Advice002 | 188 | 6 | 3 | 15 |
| ✅ | `semt.014.002.05` | Intra Position Movement Status Advice002 | 189 | 6 | 3 | 15 |
| ✅ | `semt.014.002.06` | Intra Position Movement Status Advice002 | 189 | 6 | 3 | 15 |
| ✅ | `semt.014.002.07` **latest** | Intra Position Movement Status Advice002 | 203 | 9 | 3 | 15 |
| ✅ | `semt.015.001.01` | Intra Position Movement Confirmation | 413 | 9 | 5 | 20 |
| ✅ | `semt.015.001.02` | Intra Position Movement Confirmation | 390 | 19 | 8 | 22 |
| ✅ | `semt.015.001.03` | Intra Position Movement Confirmation | 390 | 21 | 8 | 20 |
| ✅ | `semt.015.001.04` | Intra Position Movement Confirmation | 390 | 21 | 8 | 20 |
| ✅ | `semt.015.001.05` | Intra Position Movement Confirmation | 380 | 11 | 4 | 20 |
| ✅ | `semt.015.001.06` | Intra Position Movement Confirmation | 380 | 11 | 4 | 20 |
| ✅ | `semt.015.001.07` | Intra Position Movement Confirmation | 380 | 11 | 4 | 20 |
| ✅ | `semt.015.001.08` | Intra Position Movement Confirmation | 380 | 11 | 4 | 20 |
| ✅ | `semt.015.001.09` | Intra Position Movement Confirmation | 407 | 14 | 4 | 20 |
| ✅ | `semt.015.001.10` **latest** | Intra Position Movement Confirmation | 415 | 14 | 4 | 20 |
| ✅ | `semt.015.002.05` | Intra Position Movement Confirmation002 | 400 | 11 | 4 | 20 |
| ✅ | `semt.015.002.06` | Intra Position Movement Confirmation002 | 400 | 11 | 4 | 20 |
| ✅ | `semt.015.002.07` | Intra Position Movement Confirmation002 | 400 | 11 | 4 | 20 |
| ✅ | `semt.015.002.08` | Intra Position Movement Confirmation002 | 400 | 11 | 4 | 20 |
| ✅ | `semt.015.002.09` **latest** | Intra Position Movement Confirmation002 | 430 | 14 | 4 | 20 |
| ✅ | `semt.016.001.01` | Intra Position Movement Posting Report | 456 | 10 | 5 | 22 |
| ✅ | `semt.016.001.02` | Intra Position Movement Posting Report | 434 | 20 | 8 | 24 |
| ✅ | `semt.016.001.03` | Intra Position Movement Posting Report | 400 | 20 | 6 | 22 |
| ✅ | `semt.016.001.04` | Intra Position Movement Posting Report | 400 | 20 | 6 | 22 |
| ✅ | `semt.016.001.05` | Intra Position Movement Posting Report | 392 | 12 | 4 | 22 |
| ✅ | `semt.016.001.06` | Intra Position Movement Posting Report | 393 | 12 | 4 | 22 |
| ✅ | `semt.016.001.07` | Intra Position Movement Posting Report | 393 | 12 | 4 | 22 |
| ✅ | `semt.016.001.08` | Intra Position Movement Posting Report | 393 | 12 | 4 | 22 |
| ✅ | `semt.016.001.09` | Intra Position Movement Posting Report | 417 | 15 | 4 | 22 |
| ✅ | `semt.016.001.10` **latest** | Intra Position Movement Posting Report | 423 | 15 | 4 | 22 |
| ✅ | `semt.016.002.05` | Intra Position Movement Posting Report002 | 412 | 12 | 4 | 22 |
| ✅ | `semt.016.002.06` | Intra Position Movement Posting Report002 | 413 | 12 | 4 | 22 |
| ✅ | `semt.016.002.07` | Intra Position Movement Posting Report002 | 413 | 12 | 4 | 22 |
| ✅ | `semt.016.002.08` | Intra Position Movement Posting Report002 | 413 | 12 | 4 | 22 |
| ✅ | `semt.016.002.09` **latest** | Intra Position Movement Posting Report002 | 440 | 15 | 4 | 22 |
| ✅ | `semt.017.001.01` | Securities Transaction Posting Report | 1,667 | 61 | 48 | 60 |
| ✅ | `semt.017.001.02` | Securities Transaction Posting Report | 1,620 | 69 | 52 | 62 |
| ✅ | `semt.017.001.03` | Securities Transaction Posting Report | 1,620 | 69 | 52 | 62 |
| ✅ | `semt.017.001.04` | Securities Transaction Posting Report | 1,624 | 69 | 52 | 62 |
| ✅ | `semt.017.001.05` | Securities Transaction Posting Report | 1,626 | 71 | 50 | 62 |
| ✅ | `semt.017.001.06` | Securities Transaction Posting Report | 1,631 | 40 | 19 | 62 |
| ✅ | `semt.017.001.07` | Securities Transaction Posting Report | 1,635 | 40 | 19 | 62 |
| ✅ | `semt.017.001.08` | Securities Transaction Posting Report | 1,635 | 40 | 19 | 62 |
| ✅ | `semt.017.001.09` | Securities Transaction Posting Report | 1,767 | 40 | 19 | 63 |
| ✅ | `semt.017.001.10` | Securities Transaction Posting Report | 1,767 | 40 | 19 | 63 |
| ✅ | `semt.017.001.11` | Securities Transaction Posting Report | 1,767 | 40 | 19 | 63 |
| ✅ | `semt.017.001.12` | Securities Transaction Posting Report | 2,011 | 85 | 19 | 64 |
| ✅ | `semt.017.001.13` | Securities Transaction Posting Report | 2,049 | 85 | 21 | 64 |
| ✅ | `semt.017.001.14` **latest** | Securities Transaction Posting Report | 2,101 | 93 | 23 | 66 |
| ✅ | `semt.017.002.06` | Securities Transaction Posting Report002 | 1,527 | 40 | 19 | 62 |
| ✅ | `semt.017.002.07` | Securities Transaction Posting Report002 | 1,531 | 40 | 19 | 62 |
| ✅ | `semt.017.002.08` | Securities Transaction Posting Report002 | 1,531 | 40 | 19 | 62 |
| ✅ | `semt.017.002.09` | Securities Transaction Posting Report002 | 1,658 | 40 | 19 | 63 |
| ✅ | `semt.017.002.10` | Securities Transaction Posting Report002 | 1,658 | 40 | 19 | 63 |
| ✅ | `semt.017.002.11` | Securities Transaction Posting Report002 | 1,658 | 40 | 19 | 63 |
| ✅ | `semt.017.002.12` **latest** | Securities Transaction Posting Report002 | 1,949 | 85 | 19 | 64 |
| ✅ | `semt.018.001.01` | Securities Transaction Pending Report | 1,748 | 70 | 54 | 93 |
| ✅ | `semt.018.001.02` | Securities Transaction Pending Report | 1,720 | 78 | 58 | 97 |
| ✅ | `semt.018.001.03` | Securities Transaction Pending Report | 1,760 | 78 | 68 | 89 |
| ✅ | `semt.018.001.04` | Securities Transaction Pending Report | 1,764 | 78 | 68 | 89 |
| ✅ | `semt.018.001.05` | Securities Transaction Pending Report | 1,766 | 80 | 66 | 89 |
| ✅ | `semt.018.001.06` | Securities Transaction Pending Report | 1,766 | 80 | 66 | 89 |
| ✅ | `semt.018.001.07` | Securities Transaction Pending Report | 1,765 | 47 | 15 | 89 |
| ✅ | `semt.018.001.08` | Securities Transaction Pending Report | 1,769 | 47 | 15 | 89 |
| ✅ | `semt.018.001.09` | Securities Transaction Pending Report | 1,769 | 47 | 15 | 89 |
| ✅ | `semt.018.001.10` | Securities Transaction Pending Report | 1,769 | 47 | 15 | 89 |
| ✅ | `semt.018.001.11` | Securities Transaction Pending Report | 1,769 | 47 | 15 | 89 |
| ✅ | `semt.018.001.12` | Securities Transaction Pending Report | 1,769 | 47 | 15 | 89 |
| ✅ | `semt.018.001.13` | Securities Transaction Pending Report | 2,015 | 90 | 15 | 89 |
| ✅ | `semt.018.001.14` | Securities Transaction Pending Report | 2,041 | 90 | 15 | 89 |
| ✅ | `semt.018.001.15` **latest** | Securities Transaction Pending Report | 2,111 | 102 | 17 | 91 |
| ✅ | `semt.018.002.07` | Securities Transaction Pending Report002 | 1,691 | 47 | 15 | 89 |
| ✅ | `semt.018.002.08` | Securities Transaction Pending Report002 | 1,695 | 47 | 15 | 89 |
| ✅ | `semt.018.002.09` | Securities Transaction Pending Report002 | 1,695 | 47 | 15 | 89 |
| ✅ | `semt.018.002.10` | Securities Transaction Pending Report002 | 1,695 | 47 | 15 | 89 |
| ✅ | `semt.018.002.11` | Securities Transaction Pending Report002 | 1,695 | 47 | 15 | 89 |
| ✅ | `semt.018.002.12` | Securities Transaction Pending Report002 | 1,695 | 47 | 15 | 89 |
| ✅ | `semt.018.002.13` **latest** | Securities Transaction Pending Report002 | 1,985 | 90 | 15 | 89 |
| ✅ | `semt.019.001.01` | Securities Settlement Transaction Allegement Report | 2,157 | 121 | 46 | 63 |
| ✅ | `semt.019.001.02` | Securities Settlement Transaction Allegement Report | 1,493 | 87 | 47 | 54 |
| ✅ | `semt.019.001.03` | Securities Settlement Transaction Allegement Report | 1,463 | 87 | 45 | 52 |
| ✅ | `semt.019.001.04` | Securities Settlement Transaction Allegement Report | 1,464 | 88 | 44 | 52 |
| ✅ | `semt.019.001.05` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 30 | 52 |
| ✅ | `semt.019.001.06` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 30 | 52 |
| ✅ | `semt.019.001.07` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 30 | 52 |
| ✅ | `semt.019.001.08` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 30 | 52 |
| ✅ | `semt.019.001.09` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 30 | 52 |
| ✅ | `semt.019.001.10` | Securities Settlement Transaction Allegement Report | 1,550 | 51 | 30 | 52 |
| ✅ | `semt.019.001.11` | Securities Settlement Transaction Allegement Report | 1,572 | 51 | 30 | 52 |
| ✅ | `semt.019.001.12` **latest** | Securities Settlement Transaction Allegement Report | 1,603 | 55 | 31 | 53 |
| ✅ | `semt.019.002.05` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 30 | 52 |
| ✅ | `semt.019.002.06` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 30 | 52 |
| ✅ | `semt.019.002.07` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 30 | 52 |
| ✅ | `semt.019.002.08` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 30 | 52 |
| ✅ | `semt.019.002.09` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 30 | 52 |
| ✅ | `semt.019.002.10` **latest** | Securities Settlement Transaction Allegement Report002 | 1,535 | 51 | 30 | 52 |
| ✅ | `semt.020.001.01` | Securities Message Cancellation Advice | 102 | 3 | 1 | 0 |
| ✅ | `semt.020.001.02` | Securities Message Cancellation Advice | 58 | 2 | 2 | 8 |
| ✅ | `semt.020.001.03` | Securities Message Cancellation Advice | 58 | 2 | 2 | 8 |
| ✅ | `semt.020.001.04` | Securities Message Cancellation Advice | 60 | 2 | 2 | 8 |
| ✅ | `semt.020.001.05` | Securities Message Cancellation Advice | 60 | 0 | 1 | 8 |
| ✅ | `semt.020.001.06` | Securities Message Cancellation Advice | 66 | 0 | 1 | 8 |
| ✅ | `semt.020.001.07` **latest** | Securities Message Cancellation Advice | 76 | 3 | 1 | 8 |
| ✅ | `semt.020.002.05` | Securities Message Cancellation Advice002 | 76 | 0 | 1 | 8 |
| ✅ | `semt.020.002.06` | Securities Message Cancellation Advice002 | 82 | 0 | 1 | 8 |
| ✅ | `semt.020.002.07` **latest** | Securities Message Cancellation Advice002 | 97 | 3 | 1 | 8 |
| ✅ | `semt.021.001.01` | Securities Statement Query | 360 | 2 | 3 | 31 |
| ✅ | `semt.021.001.02` | Securities Statement Query | 311 | 6 | 5 | 32 |
| ✅ | `semt.021.001.03` | Securities Statement Query | 311 | 6 | 5 | 32 |
| ✅ | `semt.021.001.04` | Securities Statement Query | 311 | 6 | 5 | 32 |
| ✅ | `semt.021.001.05` | Securities Statement Query | 311 | 6 | 5 | 32 |
| ✅ | `semt.021.001.06` | Securities Statement Query | 311 | 4 | 4 | 32 |
| ✅ | `semt.021.001.07` | Securities Statement Query | 311 | 4 | 4 | 32 |
| ✅ | `semt.021.001.08` | Securities Statement Query | 321 | 7 | 4 | 32 |
| ✅ | `semt.021.001.09` **latest** | Securities Statement Query | 324 | 7 | 4 | 32 |
| ✅ | `semt.021.002.06` | Securities Statement Query002 | 316 | 4 | 4 | 32 |
| ✅ | `semt.021.002.07` | Securities Statement Query002 | 316 | 4 | 4 | 32 |
| ✅ | `semt.021.002.08` **latest** | Securities Statement Query002 | 328 | 7 | 4 | 32 |
| ✅ | `semt.022.001.01` | Securities Settlement Transaction Audit Trail Report | 426 | 11 | 20 | 45 |
| ✅ | `semt.022.001.02` | Securities Settlement Transaction Audit Trail Report | 426 | 11 | 20 | 45 |
| ✅ | `semt.022.001.03` | Securities Settlement Transaction Audit Trail Report | 424 | 7 | 2 | 45 |
| ✅ | `semt.022.001.04` | Securities Settlement Transaction Audit Trail Report | 424 | 7 | 2 | 45 |
| ✅ | `semt.022.001.05` | Securities Settlement Transaction Audit Trail Report | 433 | 10 | 2 | 45 |
| ✅ | `semt.022.001.06` | Securities Settlement Transaction Audit Trail Report | 440 | 10 | 2 | 45 |
| ✅ | `semt.022.001.07` **latest** | Securities Settlement Transaction Audit Trail Report | 451 | 12 | 2 | 45 |
| ✅ | `semt.022.002.03` | Securities Settlement Transaction Audit Trail Report002 | 468 | 7 | 2 | 45 |
| ✅ | `semt.022.002.04` | Securities Settlement Transaction Audit Trail Report002 | 468 | 7 | 2 | 45 |
| ✅ | `semt.022.002.05` **latest** | Securities Settlement Transaction Audit Trail Report002 | 479 | 10 | 2 | 45 |
| ✅ | `semt.023.001.01` | Securities End Of Process Report | 669 | 1 | 16 | 27 |
| ✅ | `semt.023.001.02` **latest** | Securities End Of Process Report | 669 | 1 | 16 | 27 |
| ✅ | `semt.024.001.01` **latest** | Total Portfolio Valuation Report | 245 | 4 | 6 | 9 |
| ✅ | `semt.025.001.01` **latest** | Securities Account Position Query | 172 | 7 | 3 | 4 |
| ✅ | `semt.026.001.01` **latest** | Securities Settlement Transaction Query | 1,184 | 17 | 2 | 10 |
| ✅ | `semt.027.001.01` **latest** | Securities Settlement Transaction Query Response | 1,412 | 35 | 14 | 68 |
| ✅ | `semt.028.001.01` **latest** | Intra Position Movement Query | 584 | 6 | 2 | 6 |
| ✅ | `semt.029.001.01` **latest** | Intra Position Movement Query Response | 785 | 22 | 6 | 44 |
| ✅ | `semt.030.001.01` **latest** | Securities Settlement Conditions Modification Request Query | 142 | 0 | 1 | 3 |
| ✅ | `semt.031.001.01` **latest** | Securities Settlement Conditions Modification Request Report | 954 | 26 | 5 | 36 |
| ✅ | `semt.032.001.01` **latest** | Securities Transaction Cancellation Request Query | 142 | 0 | 1 | 3 |
| ✅ | `semt.033.001.01` **latest** | Securities Transaction Cancellation Request Report | 855 | 24 | 3 | 33 |
| ✅ | `semt.034.001.01` **latest** | Intra Position Movement Pending Report | 701 | 17 | 5 | 41 |
| ✅ | `semt.040.001.01` **latest** | Securities Account Position Response | 2,829 | 64 | 28 | 105 |
| ✅ | `semt.041.001.01` | Securities Balance Transparency Report | 2,949 | 85 | 58 | 108 |
| ✅ | `semt.041.001.02` **latest** | Securities Balance Transparency Report | 2,964 | 86 | 59 | 109 |
| ✅ | `semt.042.001.01` **latest** | Securities Balance Transparency Report Status Advice | 141 | 8 | 3 | 8 |
| ✅ | `semt.044.001.01` **latest** | Securities Transaction Penalties Report | 655 | 6 | 3 | 21 |

[All areas](../MessageCoverage.md)
