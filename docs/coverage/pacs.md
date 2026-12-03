# pacs: Payments Clearing and Settlement

98 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `pacs.002.001.02` | Payment Status Report | 1,816 | 14 | 19 |
| ✅ | `pacs.002.001.03` | FI To FI Payment Status Report | 1,277 | 17 | 66 |
| ✅ | `pacs.002.001.04` | FI To FI Payment Status Report | 1,301 | 17 | 69 |
| ✅ | `pacs.002.001.05` | FI To FI Payment Status Report | 1,304 | 17 | 71 |
| ✅ | `pacs.002.001.06` | FI To FI Payment Status Report | 1,477 | 20 | 80 |
| ✅ | `pacs.002.001.07` | FI To FI Payment Status Report | 1,513 | 20 | 83 |
| ✅ | `pacs.002.001.08` | FI To FI Payment Status Report | 1,525 | 20 | 85 |
| ✅ | `pacs.002.001.09` | FI To FI Payment Status Report | 1,697 | 20 | 90 |
| ✅ | `pacs.002.001.10` | FI To FI Payment Status Report | 2,445 | 20 | 146 |
| ✅ | `pacs.002.001.11` | FI To FI Payment Status Report | 2,479 | 18 | 153 |
| ✅ | `pacs.002.001.12` | FI To FI Payment Status Report | 2,483 | 29 | 153 |
| ✅ | `pacs.002.001.13` | FI To FI Payment Status Report | 2,493 | 29 | 154 |
| ✅ | `pacs.002.001.14` | FI To FI Payment Status Report | 2,616 | 31 | 153 |
| ✅ | `pacs.002.001.15` | FI To FI Payment Status Report | 2,617 | 31 | 153 |
| ✅ | `pacs.002.001.16` **latest** | FI To FI Payment Status Report | 2,621 | 31 | 153 |
| ✅ | `pacs.003.001.01` | FI To FI Customer Direct Debit | 1,567 | 19 | 18 |
| ✅ | `pacs.003.001.02` | FI To FI Customer Direct Debit | 1,278 | 22 | 67 |
| ✅ | `pacs.003.001.03` | FI To FI Customer Direct Debit | 1,302 | 22 | 70 |
| ✅ | `pacs.003.001.04` | FI To FI Customer Direct Debit | 1,305 | 22 | 72 |
| ✅ | `pacs.003.001.05` | FI To FI Customer Direct Debit | 1,471 | 21 | 82 |
| ✅ | `pacs.003.001.06` | FI To FI Customer Direct Debit | 1,507 | 21 | 85 |
| ✅ | `pacs.003.001.07` | FI To FI Customer Direct Debit | 1,515 | 21 | 87 |
| ✅ | `pacs.003.001.08` | FI To FI Customer Direct Debit | 2,148 | 22 | 135 |
| ✅ | `pacs.003.001.09` | FI To FI Customer Direct Debit | 2,148 | 33 | 135 |
| ✅ | `pacs.003.001.10` | FI To FI Customer Direct Debit | 2,153 | 33 | 136 |
| ✅ | `pacs.003.001.11` | FI To FI Customer Direct Debit | 2,245 | 33 | 135 |
| ✅ | `pacs.003.001.12` **latest** | FI To FI Customer Direct Debit | 2,254 | 34 | 136 |
| ✅ | `pacs.004.001.01` | Payment Return | 1,852 | 25 | 24 |
| ✅ | `pacs.004.001.02` | Payment Return | 1,509 | 37 | 79 |
| ✅ | `pacs.004.001.03` | Payment Return | 1,537 | 37 | 82 |
| ✅ | `pacs.004.001.04` | Payment Return | 1,540 | 37 | 84 |
| ✅ | `pacs.004.001.05` | Payment Return | 1,707 | 37 | 93 |
| ✅ | `pacs.004.001.06` | Payment Return | 1,743 | 37 | 96 |
| ✅ | `pacs.004.001.07` | Payment Return | 1,755 | 37 | 98 |
| ✅ | `pacs.004.001.08` | Payment Return | 2,684 | 37 | 126 |
| ✅ | `pacs.004.001.09` | Payment Return | 3,969 | 37 | 223 |
| ✅ | `pacs.004.001.10` | Payment Return | 5,778 | 51 | 350 |
| ✅ | `pacs.004.001.11` | Payment Return | 5,811 | 87 | 356 |
| ✅ | `pacs.004.001.12` | Payment Return | 5,816 | 87 | 357 |
| ✅ | `pacs.004.001.13` | Payment Return | 6,102 | 89 | 355 |
| ✅ | `pacs.004.001.14` | Payment Return | 7,547 | 115 | 444 |
| ✅ | `pacs.004.001.15` **latest** | Payment Return | 7,557 | 115 | 444 |
| ✅ | `pacs.006.001.01` **latest** | Payment Cancellation Request | 1,746 | 10 | 18 |
| ✅ | `pacs.007.001.01` | FI To FI Payment Reversal | 1,846 | 22 | 24 |
| ✅ | `pacs.007.001.02` | FI To FI Payment Reversal | 1,502 | 34 | 79 |
| ✅ | `pacs.007.001.03` | FI To FI Payment Reversal | 1,530 | 34 | 82 |
| ✅ | `pacs.007.001.04` | FI To FI Payment Reversal | 1,533 | 34 | 84 |
| ✅ | `pacs.007.001.05` | FI To FI Payment Reversal | 1,705 | 35 | 93 |
| ✅ | `pacs.007.001.06` | FI To FI Payment Reversal | 1,741 | 35 | 96 |
| ✅ | `pacs.007.001.07` | FI To FI Payment Reversal | 1,753 | 35 | 98 |
| ✅ | `pacs.007.001.08` | FI To FI Payment Reversal | 1,925 | 35 | 103 |
| ✅ | `pacs.007.001.09` | FI To FI Payment Reversal | 2,772 | 35 | 169 |
| ✅ | `pacs.007.001.10` | FI To FI Payment Reversal | 2,806 | 33 | 176 |
| ✅ | `pacs.007.001.11` | FI To FI Payment Reversal | 2,806 | 48 | 176 |
| ✅ | `pacs.007.001.12` | FI To FI Payment Reversal | 2,811 | 48 | 177 |
| ✅ | `pacs.007.001.13` | FI To FI Payment Reversal | 2,946 | 50 | 176 |
| ✅ | `pacs.007.001.14` **latest** | FI To FI Payment Reversal | 2,950 | 50 | 176 |
| ✅ | `pacs.008.001.01` | FI To FI Customer Credit Transfer | 1,535 | 26 | 19 |
| ✅ | `pacs.008.001.02` | FI To FI Customer Credit Transfer | 1,249 | 32 | 64 |
| ✅ | `pacs.008.001.03` | FI To FI Customer Credit Transfer | 1,274 | 32 | 67 |
| ✅ | `pacs.008.001.04` | FI To FI Customer Credit Transfer | 1,277 | 32 | 69 |
| ✅ | `pacs.008.001.05` | FI To FI Customer Credit Transfer | 1,466 | 29 | 75 |
| ✅ | `pacs.008.001.06` | FI To FI Customer Credit Transfer | 1,502 | 29 | 78 |
| ✅ | `pacs.008.001.07` | FI To FI Customer Credit Transfer | 1,622 | 33 | 84 |
| ✅ | `pacs.008.001.08` | FI To FI Customer Credit Transfer | 2,315 | 34 | 140 |
| ✅ | `pacs.008.001.09` | FI To FI Customer Credit Transfer | 2,350 | 34 | 147 |
| ✅ | `pacs.008.001.10` | FI To FI Customer Credit Transfer | 2,350 | 48 | 147 |
| ✅ | `pacs.008.001.11` | FI To FI Customer Credit Transfer | 2,355 | 48 | 148 |
| ✅ | `pacs.008.001.12` | FI To FI Customer Credit Transfer | 2,453 | 48 | 147 |
| ✅ | `pacs.008.001.13` | FI To FI Customer Credit Transfer | 2,539 | 50 | 150 |
| ✅ | `pacs.008.001.14` **latest** | FI To FI Customer Credit Transfer | 2,548 | 51 | 151 |
| ✅ | `pacs.009.001.01` | Financial Institution Credit Transfer | 1,245 | 23 | 14 |
| ✅ | `pacs.009.001.02` | Financial Institution Credit Transfer | 1,699 | 31 | 85 |
| ✅ | `pacs.009.001.03` | Financial Institution Credit Transfer | 1,740 | 31 | 90 |
| ✅ | `pacs.009.001.04` | Financial Institution Credit Transfer | 1,743 | 31 | 92 |
| ✅ | `pacs.009.001.05` | Financial Institution Credit Transfer | 1,939 | 31 | 97 |
| ✅ | `pacs.009.001.06` | Financial Institution Credit Transfer | 1,975 | 31 | 100 |
| ✅ | `pacs.009.001.07` | Financial Institution Credit Transfer | 2,215 | 39 | 112 |
| ✅ | `pacs.009.001.08` | Financial Institution Credit Transfer | 3,246 | 40 | 200 |
| ✅ | `pacs.009.001.09` | Financial Institution Credit Transfer | 3,246 | 40 | 200 |
| ✅ | `pacs.009.001.10` | Financial Institution Credit Transfer | 3,246 | 64 | 200 |
| ✅ | `pacs.009.001.11` | Financial Institution Credit Transfer | 3,442 | 65 | 204 |
| ✅ | `pacs.009.001.12` | Financial Institution Credit Transfer | 4,819 | 93 | 289 |
| ✅ | `pacs.009.001.13` **latest** | Financial Institution Credit Transfer | 4,859 | 95 | 291 |
| ✅ | `pacs.010.001.02` | Financial Institution Direct Debit | 735 | 11 | 36 |
| ✅ | `pacs.010.001.03` | Financial Institution Direct Debit | 1,124 | 12 | 70 |
| ✅ | `pacs.010.001.04` | Financial Institution Direct Debit | 1,124 | 12 | 70 |
| ✅ | `pacs.010.001.05` | Financial Institution Direct Debit | 1,124 | 19 | 70 |
| ✅ | `pacs.010.001.06` **latest** | Financial Institution Direct Debit | 1,176 | 19 | 70 |
| ✅ | `pacs.028.001.01` | FI To FI Payment Status Request | 1,370 | 13 | 77 |
| ✅ | `pacs.028.001.02` | FI To FI Payment Status Request | 1,542 | 13 | 82 |
| ✅ | `pacs.028.001.03` | FI To FI Payment Status Request | 2,219 | 13 | 134 |
| ✅ | `pacs.028.001.04` | FI To FI Payment Status Request | 2,253 | 11 | 141 |
| ✅ | `pacs.028.001.05` | FI To FI Payment Status Request | 2,253 | 22 | 141 |
| ✅ | `pacs.028.001.06` | FI To FI Payment Status Request | 2,362 | 24 | 140 |
| ✅ | `pacs.028.001.07` **latest** | FI To FI Payment Status Request | 2,366 | 24 | 140 |
| ✅ | `pacs.029.001.01` | Multilateral Settlement Request | 234 | 5 | 18 |
| ✅ | `pacs.029.001.02` **latest** | Multilateral Settlement Request | 244 | 5 | 18 |

[All areas](../MessageCoverage.md)
