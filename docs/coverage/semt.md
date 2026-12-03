# semt: Securities Management

206 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `semt.001.001.01` | Securities Message Rejection | 124 | 0 | 2 |
| ✅ | `semt.001.001.02` | Securities Message Rejection | 97 | 0 | 2 |
| ✅ | `semt.001.001.03` | Securities Message Rejection | 98 | 0 | 1 |
| ✅ | `semt.001.001.04` **latest** | Securities Message Rejection | 141 | 0 | 1 |
| ✅ | `semt.002.001.01` | Custody Statement Of Holdings | 1,175 | 8 | 30 |
| ✅ | `semt.002.001.02` | Custody Statement Of Holdings | 1,183 | 11 | 30 |
| ✅ | `semt.002.001.03` | Securities Balance Custody Report | 2,683 | 78 | 140 |
| ✅ | `semt.002.001.04` | Securities Balance Custody Report | 2,636 | 94 | 146 |
| ✅ | `semt.002.001.05` | Securities Balance Custody Report | 2,504 | 94 | 132 |
| ✅ | `semt.002.001.06` | Securities Balance Custody Report | 2,792 | 110 | 132 |
| ✅ | `semt.002.001.07` | Securities Balance Custody Report | 2,792 | 110 | 132 |
| ✅ | `semt.002.001.08` | Securities Balance Custody Report | 2,832 | 110 | 138 |
| ✅ | `semt.002.001.09` | Securities Balance Custody Report | 2,828 | 60 | 130 |
| ✅ | `semt.002.001.10` | Securities Balance Custody Report | 2,829 | 60 | 130 |
| ✅ | `semt.002.001.11` | Securities Balance Custody Report | 2,966 | 66 | 132 |
| ✅ | `semt.002.001.12` **latest** | Securities Balance Custody Report | 2,992 | 66 | 136 |
| ✅ | `semt.002.002.09` | Securities Balance Custody Report002 | 2,830 | 60 | 130 |
| ✅ | `semt.002.002.10` | Securities Balance Custody Report002 | 2,831 | 60 | 130 |
| ✅ | `semt.002.002.11` **latest** | Securities Balance Custody Report002 | 2,974 | 66 | 132 |
| ✅ | `semt.003.001.01` | Accounting Statement Of Holdings | 1,065 | 8 | 30 |
| ✅ | `semt.003.001.02` | Accounting Statement Of Holdings | 1,073 | 11 | 30 |
| ✅ | `semt.003.001.03` | Securities Balance Accounting Report | 2,401 | 68 | 109 |
| ✅ | `semt.003.001.04` | Securities Balance Accounting Report | 2,354 | 84 | 115 |
| ✅ | `semt.003.001.05` | Securities Balance Accounting Report | 2,270 | 84 | 101 |
| ✅ | `semt.003.001.06` | Securities Balance Accounting Report | 2,342 | 88 | 101 |
| ✅ | `semt.003.001.07` | Securities Balance Accounting Report | 2,342 | 88 | 101 |
| ✅ | `semt.003.001.08` | Securities Balance Accounting Report | 2,382 | 88 | 107 |
| ✅ | `semt.003.001.09` | Securities Balance Accounting Report | 2,366 | 58 | 99 |
| ✅ | `semt.003.001.10` | Securities Balance Accounting Report | 2,367 | 58 | 99 |
| ✅ | `semt.003.001.11` | Securities Balance Accounting Report | 2,464 | 64 | 101 |
| ✅ | `semt.003.001.12` **latest** | Securities Balance Accounting Report | 2,490 | 64 | 105 |
| ✅ | `semt.003.002.09` | Securities Balance Accounting Report002 | 2,368 | 58 | 99 |
| ✅ | `semt.003.002.10` | Securities Balance Accounting Report002 | 2,369 | 58 | 99 |
| ✅ | `semt.003.002.11` **latest** | Securities Balance Accounting Report002 | 2,472 | 64 | 101 |
| ✅ | `semt.004.001.01` | Custody Statement Of Holdings Cancellation | 1,179 | 8 | 30 |
| ✅ | `semt.004.001.02` **latest** | Custody Statement Of Holdings Cancellation | 1,181 | 11 | 30 |
| ✅ | `semt.005.001.01` | Accounting Statement Of Holdings Cancellation | 1,069 | 8 | 30 |
| ✅ | `semt.005.001.02` **latest** | Accounting Statement Of Holdings Cancellation | 1,071 | 11 | 30 |
| ✅ | `semt.006.001.01` | Statement Of Investment Fund Transactions | 365 | 5 | 12 |
| ✅ | `semt.006.001.02` **latest** | Statement Of Investment Fund Transactions | 378 | 6 | 11 |
| ✅ | `semt.007.001.01` | Statement Of Investment Fund Transactions Cancellation | 370 | 5 | 12 |
| ✅ | `semt.007.001.02` **latest** | Statement Of Investment Fund Transactions Cancellation | 377 | 6 | 11 |
| ✅ | `semt.013.001.01` | Intra Position Movement Instruction | 421 | 10 | 25 |
| ✅ | `semt.013.001.02` | Intra Position Movement Instruction | 392 | 17 | 28 |
| ✅ | `semt.013.001.03` | Intra Position Movement Instruction | 399 | 19 | 26 |
| ✅ | `semt.013.001.04` | Intra Position Movement Instruction | 391 | 11 | 22 |
| ✅ | `semt.013.001.05` | Intra Position Movement Instruction | 391 | 11 | 22 |
| ✅ | `semt.013.001.06` | Intra Position Movement Instruction | 412 | 14 | 22 |
| ✅ | `semt.013.001.07` **latest** | Intra Position Movement Instruction | 417 | 14 | 22 |
| ✅ | `semt.013.002.04` | Intra Position Movement Instruction002 | 415 | 11 | 22 |
| ✅ | `semt.013.002.05` | Intra Position Movement Instruction002 | 415 | 11 | 22 |
| ✅ | `semt.013.002.06` **latest** | Intra Position Movement Instruction002 | 438 | 14 | 22 |
| ✅ | `semt.014.001.01` | Intra Position Movement Status Advice | 221 | 7 | 20 |
| ✅ | `semt.014.001.02` | Intra Position Movement Status Advice | 173 | 11 | 22 |
| ✅ | `semt.014.001.03` | Intra Position Movement Status Advice | 176 | 11 | 22 |
| ✅ | `semt.014.001.04` | Intra Position Movement Status Advice | 171 | 6 | 17 |
| ✅ | `semt.014.001.05` | Intra Position Movement Status Advice | 172 | 6 | 17 |
| ✅ | `semt.014.001.06` | Intra Position Movement Status Advice | 172 | 6 | 17 |
| ✅ | `semt.014.001.07` | Intra Position Movement Status Advice | 184 | 9 | 17 |
| ✅ | `semt.014.001.08` | Intra Position Movement Status Advice | 186 | 9 | 17 |
| ✅ | `semt.014.001.09` **latest** | Intra Position Movement Status Advice | 194 | 9 | 17 |
| ✅ | `semt.014.002.04` | Intra Position Movement Status Advice002 | 188 | 6 | 17 |
| ✅ | `semt.014.002.05` | Intra Position Movement Status Advice002 | 189 | 6 | 17 |
| ✅ | `semt.014.002.06` | Intra Position Movement Status Advice002 | 189 | 6 | 17 |
| ✅ | `semt.014.002.07` **latest** | Intra Position Movement Status Advice002 | 203 | 9 | 17 |
| ✅ | `semt.015.001.01` | Intra Position Movement Confirmation | 413 | 9 | 25 |
| ✅ | `semt.015.001.02` | Intra Position Movement Confirmation | 390 | 19 | 28 |
| ✅ | `semt.015.001.03` | Intra Position Movement Confirmation | 390 | 21 | 26 |
| ✅ | `semt.015.001.04` | Intra Position Movement Confirmation | 390 | 21 | 26 |
| ✅ | `semt.015.001.05` | Intra Position Movement Confirmation | 380 | 11 | 22 |
| ✅ | `semt.015.001.06` | Intra Position Movement Confirmation | 380 | 11 | 22 |
| ✅ | `semt.015.001.07` | Intra Position Movement Confirmation | 380 | 11 | 22 |
| ✅ | `semt.015.001.08` | Intra Position Movement Confirmation | 380 | 11 | 22 |
| ✅ | `semt.015.001.09` | Intra Position Movement Confirmation | 407 | 14 | 22 |
| ✅ | `semt.015.001.10` **latest** | Intra Position Movement Confirmation | 415 | 14 | 22 |
| ✅ | `semt.015.002.05` | Intra Position Movement Confirmation002 | 400 | 11 | 22 |
| ✅ | `semt.015.002.06` | Intra Position Movement Confirmation002 | 400 | 11 | 22 |
| ✅ | `semt.015.002.07` | Intra Position Movement Confirmation002 | 400 | 11 | 22 |
| ✅ | `semt.015.002.08` | Intra Position Movement Confirmation002 | 400 | 11 | 22 |
| ✅ | `semt.015.002.09` **latest** | Intra Position Movement Confirmation002 | 430 | 14 | 22 |
| ✅ | `semt.016.001.01` | Intra Position Movement Posting Report | 456 | 10 | 27 |
| ✅ | `semt.016.001.02` | Intra Position Movement Posting Report | 434 | 20 | 30 |
| ✅ | `semt.016.001.03` | Intra Position Movement Posting Report | 400 | 20 | 26 |
| ✅ | `semt.016.001.04` | Intra Position Movement Posting Report | 400 | 20 | 26 |
| ✅ | `semt.016.001.05` | Intra Position Movement Posting Report | 392 | 12 | 24 |
| ✅ | `semt.016.001.06` | Intra Position Movement Posting Report | 393 | 12 | 24 |
| ✅ | `semt.016.001.07` | Intra Position Movement Posting Report | 393 | 12 | 24 |
| ✅ | `semt.016.001.08` | Intra Position Movement Posting Report | 393 | 12 | 24 |
| ✅ | `semt.016.001.09` | Intra Position Movement Posting Report | 417 | 15 | 24 |
| ✅ | `semt.016.001.10` **latest** | Intra Position Movement Posting Report | 423 | 15 | 24 |
| ✅ | `semt.016.002.05` | Intra Position Movement Posting Report002 | 412 | 12 | 24 |
| ✅ | `semt.016.002.06` | Intra Position Movement Posting Report002 | 413 | 12 | 24 |
| ✅ | `semt.016.002.07` | Intra Position Movement Posting Report002 | 413 | 12 | 24 |
| ✅ | `semt.016.002.08` | Intra Position Movement Posting Report002 | 413 | 12 | 24 |
| ✅ | `semt.016.002.09` **latest** | Intra Position Movement Posting Report002 | 440 | 15 | 24 |
| ✅ | `semt.017.001.01` | Securities Transaction Posting Report | 1,667 | 61 | 107 |
| ✅ | `semt.017.001.02` | Securities Transaction Posting Report | 1,620 | 69 | 111 |
| ✅ | `semt.017.001.03` | Securities Transaction Posting Report | 1,620 | 69 | 111 |
| ✅ | `semt.017.001.04` | Securities Transaction Posting Report | 1,624 | 69 | 111 |
| ✅ | `semt.017.001.05` | Securities Transaction Posting Report | 1,626 | 71 | 109 |
| ✅ | `semt.017.001.06` | Securities Transaction Posting Report | 1,631 | 40 | 78 |
| ✅ | `semt.017.001.07` | Securities Transaction Posting Report | 1,635 | 40 | 78 |
| ✅ | `semt.017.001.08` | Securities Transaction Posting Report | 1,635 | 40 | 78 |
| ✅ | `semt.017.001.09` | Securities Transaction Posting Report | 1,767 | 40 | 79 |
| ✅ | `semt.017.001.10` | Securities Transaction Posting Report | 1,767 | 40 | 79 |
| ✅ | `semt.017.001.11` | Securities Transaction Posting Report | 1,767 | 40 | 79 |
| ✅ | `semt.017.001.12` | Securities Transaction Posting Report | 2,011 | 85 | 80 |
| ✅ | `semt.017.001.13` | Securities Transaction Posting Report | 2,049 | 85 | 82 |
| ✅ | `semt.017.001.14` **latest** | Securities Transaction Posting Report | 2,101 | 93 | 84 |
| ✅ | `semt.017.002.06` | Securities Transaction Posting Report002 | 1,527 | 40 | 78 |
| ✅ | `semt.017.002.07` | Securities Transaction Posting Report002 | 1,531 | 40 | 78 |
| ✅ | `semt.017.002.08` | Securities Transaction Posting Report002 | 1,531 | 40 | 78 |
| ✅ | `semt.017.002.09` | Securities Transaction Posting Report002 | 1,658 | 40 | 79 |
| ✅ | `semt.017.002.10` | Securities Transaction Posting Report002 | 1,658 | 40 | 79 |
| ✅ | `semt.017.002.11` | Securities Transaction Posting Report002 | 1,658 | 40 | 79 |
| ✅ | `semt.017.002.12` **latest** | Securities Transaction Posting Report002 | 1,949 | 85 | 80 |
| ✅ | `semt.018.001.01` | Securities Transaction Pending Report | 1,748 | 70 | 146 |
| ✅ | `semt.018.001.02` | Securities Transaction Pending Report | 1,720 | 78 | 152 |
| ✅ | `semt.018.001.03` | Securities Transaction Pending Report | 1,760 | 78 | 154 |
| ✅ | `semt.018.001.04` | Securities Transaction Pending Report | 1,764 | 78 | 154 |
| ✅ | `semt.018.001.05` | Securities Transaction Pending Report | 1,766 | 80 | 152 |
| ✅ | `semt.018.001.06` | Securities Transaction Pending Report | 1,766 | 80 | 152 |
| ✅ | `semt.018.001.07` | Securities Transaction Pending Report | 1,765 | 47 | 101 |
| ✅ | `semt.018.001.08` | Securities Transaction Pending Report | 1,769 | 47 | 101 |
| ✅ | `semt.018.001.09` | Securities Transaction Pending Report | 1,769 | 47 | 101 |
| ✅ | `semt.018.001.10` | Securities Transaction Pending Report | 1,769 | 47 | 101 |
| ✅ | `semt.018.001.11` | Securities Transaction Pending Report | 1,769 | 47 | 101 |
| ✅ | `semt.018.001.12` | Securities Transaction Pending Report | 1,769 | 47 | 101 |
| ✅ | `semt.018.001.13` | Securities Transaction Pending Report | 2,015 | 90 | 101 |
| ✅ | `semt.018.001.14` | Securities Transaction Pending Report | 2,041 | 90 | 101 |
| ✅ | `semt.018.001.15` **latest** | Securities Transaction Pending Report | 2,111 | 102 | 103 |
| ✅ | `semt.018.002.07` | Securities Transaction Pending Report002 | 1,691 | 47 | 101 |
| ✅ | `semt.018.002.08` | Securities Transaction Pending Report002 | 1,695 | 47 | 101 |
| ✅ | `semt.018.002.09` | Securities Transaction Pending Report002 | 1,695 | 47 | 101 |
| ✅ | `semt.018.002.10` | Securities Transaction Pending Report002 | 1,695 | 47 | 101 |
| ✅ | `semt.018.002.11` | Securities Transaction Pending Report002 | 1,695 | 47 | 101 |
| ✅ | `semt.018.002.12` | Securities Transaction Pending Report002 | 1,695 | 47 | 101 |
| ✅ | `semt.018.002.13` **latest** | Securities Transaction Pending Report002 | 1,985 | 90 | 101 |
| ✅ | `semt.019.001.01` | Securities Settlement Transaction Allegement Report | 2,157 | 121 | 91 |
| ✅ | `semt.019.001.02` | Securities Settlement Transaction Allegement Report | 1,493 | 87 | 81 |
| ✅ | `semt.019.001.03` | Securities Settlement Transaction Allegement Report | 1,463 | 87 | 77 |
| ✅ | `semt.019.001.04` | Securities Settlement Transaction Allegement Report | 1,464 | 88 | 76 |
| ✅ | `semt.019.001.05` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 62 |
| ✅ | `semt.019.001.06` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 62 |
| ✅ | `semt.019.001.07` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 62 |
| ✅ | `semt.019.001.08` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 62 |
| ✅ | `semt.019.001.09` | Securities Settlement Transaction Allegement Report | 1,431 | 28 | 62 |
| ✅ | `semt.019.001.10` | Securities Settlement Transaction Allegement Report | 1,550 | 51 | 62 |
| ✅ | `semt.019.001.11` | Securities Settlement Transaction Allegement Report | 1,572 | 51 | 62 |
| ✅ | `semt.019.001.12` **latest** | Securities Settlement Transaction Allegement Report | 1,603 | 55 | 63 |
| ✅ | `semt.019.002.05` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 62 |
| ✅ | `semt.019.002.06` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 62 |
| ✅ | `semt.019.002.07` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 62 |
| ✅ | `semt.019.002.08` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 62 |
| ✅ | `semt.019.002.09` | Securities Settlement Transaction Allegement Report002 | 1,393 | 28 | 62 |
| ✅ | `semt.019.002.10` **latest** | Securities Settlement Transaction Allegement Report002 | 1,535 | 51 | 62 |
| ✅ | `semt.020.001.01` | Securities Message Cancellation Advice | 102 | 3 | 1 |
| ✅ | `semt.020.001.02` | Securities Message Cancellation Advice | 58 | 2 | 10 |
| ✅ | `semt.020.001.03` | Securities Message Cancellation Advice | 58 | 2 | 10 |
| ✅ | `semt.020.001.04` | Securities Message Cancellation Advice | 60 | 2 | 10 |
| ✅ | `semt.020.001.05` | Securities Message Cancellation Advice | 60 | 0 | 9 |
| ✅ | `semt.020.001.06` | Securities Message Cancellation Advice | 66 | 0 | 9 |
| ✅ | `semt.020.001.07` **latest** | Securities Message Cancellation Advice | 76 | 3 | 9 |
| ✅ | `semt.020.002.05` | Securities Message Cancellation Advice002 | 76 | 0 | 9 |
| ✅ | `semt.020.002.06` | Securities Message Cancellation Advice002 | 82 | 0 | 9 |
| ✅ | `semt.020.002.07` **latest** | Securities Message Cancellation Advice002 | 97 | 3 | 9 |
| ✅ | `semt.021.001.01` | Securities Statement Query | 360 | 2 | 34 |
| ✅ | `semt.021.001.02` | Securities Statement Query | 311 | 6 | 36 |
| ✅ | `semt.021.001.03` | Securities Statement Query | 311 | 6 | 36 |
| ✅ | `semt.021.001.04` | Securities Statement Query | 311 | 6 | 36 |
| ✅ | `semt.021.001.05` | Securities Statement Query | 311 | 6 | 36 |
| ✅ | `semt.021.001.06` | Securities Statement Query | 311 | 4 | 35 |
| ✅ | `semt.021.001.07` | Securities Statement Query | 311 | 4 | 35 |
| ✅ | `semt.021.001.08` | Securities Statement Query | 321 | 7 | 35 |
| ✅ | `semt.021.001.09` **latest** | Securities Statement Query | 324 | 7 | 35 |
| ✅ | `semt.021.002.06` | Securities Statement Query002 | 316 | 4 | 35 |
| ✅ | `semt.021.002.07` | Securities Statement Query002 | 316 | 4 | 35 |
| ✅ | `semt.021.002.08` **latest** | Securities Statement Query002 | 328 | 7 | 35 |
| ✅ | `semt.022.001.01` | Securities Settlement Transaction Audit Trail Report | 426 | 11 | 65 |
| ✅ | `semt.022.001.02` | Securities Settlement Transaction Audit Trail Report | 426 | 11 | 65 |
| ✅ | `semt.022.001.03` | Securities Settlement Transaction Audit Trail Report | 424 | 7 | 47 |
| ✅ | `semt.022.001.04` | Securities Settlement Transaction Audit Trail Report | 424 | 7 | 47 |
| ✅ | `semt.022.001.05` | Securities Settlement Transaction Audit Trail Report | 433 | 10 | 47 |
| ✅ | `semt.022.001.06` | Securities Settlement Transaction Audit Trail Report | 440 | 10 | 47 |
| ✅ | `semt.022.001.07` **latest** | Securities Settlement Transaction Audit Trail Report | 451 | 12 | 47 |
| ✅ | `semt.022.002.03` | Securities Settlement Transaction Audit Trail Report002 | 468 | 7 | 47 |
| ✅ | `semt.022.002.04` | Securities Settlement Transaction Audit Trail Report002 | 468 | 7 | 47 |
| ✅ | `semt.022.002.05` **latest** | Securities Settlement Transaction Audit Trail Report002 | 479 | 10 | 47 |
| ✅ | `semt.023.001.01` | Securities End Of Process Report | 669 | 1 | 28 |
| ✅ | `semt.023.001.02` **latest** | Securities End Of Process Report | 669 | 1 | 28 |
| ✅ | `semt.024.001.01` **latest** | Total Portfolio Valuation Report | 245 | 4 | 14 |
| ✅ | `semt.025.001.01` **latest** | Securities Account Position Query | 172 | 7 | 5 |
| ✅ | `semt.026.001.01` **latest** | Securities Settlement Transaction Query | 1,184 | 17 | 11 |
| ✅ | `semt.027.001.01` **latest** | Securities Settlement Transaction Query Response | 1,412 | 35 | 80 |
| ✅ | `semt.028.001.01` **latest** | Intra Position Movement Query | 584 | 6 | 7 |
| ✅ | `semt.029.001.01` **latest** | Intra Position Movement Query Response | 785 | 22 | 48 |
| ✅ | `semt.030.001.01` **latest** | Securities Settlement Conditions Modification Request Query | 142 | 0 | 4 |
| ✅ | `semt.031.001.01` **latest** | Securities Settlement Conditions Modification Request Report | 954 | 26 | 39 |
| ✅ | `semt.032.001.01` **latest** | Securities Transaction Cancellation Request Query | 142 | 0 | 4 |
| ✅ | `semt.033.001.01` **latest** | Securities Transaction Cancellation Request Report | 855 | 24 | 34 |
| ✅ | `semt.034.001.01` **latest** | Intra Position Movement Pending Report | 701 | 17 | 44 |
| ✅ | `semt.040.001.01` **latest** | Securities Account Position Response | 2,828 | 63 | 125 |
| ✅ | `semt.041.001.01` | Securities Balance Transparency Report | 2,949 | 85 | 146 |
| ✅ | `semt.041.001.02` **latest** | Securities Balance Transparency Report | 2,964 | 86 | 148 |
| ✅ | `semt.042.001.01` **latest** | Securities Balance Transparency Report Status Advice | 141 | 8 | 9 |
| ✅ | `semt.044.001.01` **latest** | Securities Transaction Penalties Report | 655 | 6 | 23 |

[All areas](../MessageCoverage.md)
