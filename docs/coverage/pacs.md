# pacs: Payments Clearing and Settlement

98 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `pacs.002.001.02` | Payment Status Report | 1,816 | 14 | 1 | 19 |
| ✅ | `pacs.002.001.03` | FI To FI Payment Status Report | 1,277 | 17 | 1 | 66 |
| ✅ | `pacs.002.001.04` | FI To FI Payment Status Report | 1,301 | 17 | 2 | 68 |
| ✅ | `pacs.002.001.05` | FI To FI Payment Status Report | 1,305 | 18 | 3 | 68 |
| ✅ | `pacs.002.001.06` | FI To FI Payment Status Report | 1,478 | 21 | 3 | 77 |
| ✅ | `pacs.002.001.07` | FI To FI Payment Status Report | 1,514 | 21 | 3 | 80 |
| ✅ | `pacs.002.001.08` | FI To FI Payment Status Report | 1,526 | 21 | 3 | 82 |
| ✅ | `pacs.002.001.09` | FI To FI Payment Status Report | 1,698 | 21 | 3 | 87 |
| ✅ | `pacs.002.001.10` | FI To FI Payment Status Report | 2,446 | 21 | 3 | 143 |
| ✅ | `pacs.002.001.11` | FI To FI Payment Status Report | 2,480 | 19 | 3 | 150 |
| ✅ | `pacs.002.001.12` | FI To FI Payment Status Report | 2,484 | 30 | 14 | 150 |
| ✅ | `pacs.002.001.13` | FI To FI Payment Status Report | 2,494 | 30 | 14 | 151 |
| ✅ | `pacs.002.001.14` | FI To FI Payment Status Report | 2,617 | 32 | 16 | 150 |
| ✅ | `pacs.002.001.15` | FI To FI Payment Status Report | 2,618 | 32 | 16 | 150 |
| ✅ | `pacs.002.001.16` **latest** | FI To FI Payment Status Report | 2,622 | 32 | 16 | 150 |
| ✅ | `pacs.003.001.01` | FI To FI Customer Direct Debit | 1,567 | 19 | 2 | 18 |
| ✅ | `pacs.003.001.02` | FI To FI Customer Direct Debit | 1,278 | 22 | 2 | 67 |
| ✅ | `pacs.003.001.03` | FI To FI Customer Direct Debit | 1,302 | 22 | 3 | 69 |
| ✅ | `pacs.003.001.04` | FI To FI Customer Direct Debit | 1,306 | 23 | 4 | 69 |
| ✅ | `pacs.003.001.05` | FI To FI Customer Direct Debit | 1,472 | 22 | 5 | 79 |
| ✅ | `pacs.003.001.06` | FI To FI Customer Direct Debit | 1,508 | 22 | 5 | 82 |
| ✅ | `pacs.003.001.07` | FI To FI Customer Direct Debit | 1,516 | 22 | 5 | 84 |
| ✅ | `pacs.003.001.08` | FI To FI Customer Direct Debit | 2,149 | 23 | 5 | 132 |
| ✅ | `pacs.003.001.09` | FI To FI Customer Direct Debit | 2,149 | 34 | 16 | 132 |
| ✅ | `pacs.003.001.10` | FI To FI Customer Direct Debit | 2,154 | 34 | 16 | 133 |
| ✅ | `pacs.003.001.11` | FI To FI Customer Direct Debit | 2,246 | 34 | 18 | 132 |
| ✅ | `pacs.003.001.12` **latest** | FI To FI Customer Direct Debit | 2,255 | 35 | 18 | 133 |
| ✅ | `pacs.004.001.01` | Payment Return | 1,852 | 25 | 1 | 24 |
| ✅ | `pacs.004.001.02` | Payment Return | 1,509 | 37 | 1 | 79 |
| ✅ | `pacs.004.001.03` | Payment Return | 1,537 | 37 | 2 | 81 |
| ✅ | `pacs.004.001.04` | Payment Return | 1,541 | 38 | 3 | 81 |
| ✅ | `pacs.004.001.05` | Payment Return | 1,708 | 38 | 3 | 90 |
| ✅ | `pacs.004.001.06` | Payment Return | 1,744 | 38 | 3 | 93 |
| ✅ | `pacs.004.001.07` | Payment Return | 1,756 | 38 | 3 | 95 |
| ✅ | `pacs.004.001.08` | Payment Return | 2,685 | 38 | 3 | 123 |
| ✅ | `pacs.004.001.09` | Payment Return | 3,970 | 38 | 3 | 220 |
| ✅ | `pacs.004.001.10` | Payment Return | 5,779 | 52 | 7 | 346 |
| ✅ | `pacs.004.001.11` | Payment Return | 5,812 | 88 | 42 | 352 |
| ✅ | `pacs.004.001.12` | Payment Return | 5,817 | 88 | 42 | 353 |
| ✅ | `pacs.004.001.13` | Payment Return | 6,103 | 90 | 46 | 351 |
| ✅ | `pacs.004.001.14` | Payment Return | 7,548 | 116 | 62 | 439 |
| ✅ | `pacs.004.001.15` **latest** | Payment Return | 7,558 | 116 | 62 | 439 |
| ✅ | `pacs.006.001.01` **latest** | Payment Cancellation Request | 1,746 | 10 | 1 | 18 |
| ✅ | `pacs.007.001.01` | FI To FI Payment Reversal | 1,846 | 22 | 1 | 24 |
| ✅ | `pacs.007.001.02` | FI To FI Payment Reversal | 1,502 | 34 | 1 | 79 |
| ✅ | `pacs.007.001.03` | FI To FI Payment Reversal | 1,530 | 34 | 2 | 81 |
| ✅ | `pacs.007.001.04` | FI To FI Payment Reversal | 1,534 | 35 | 3 | 81 |
| ✅ | `pacs.007.001.05` | FI To FI Payment Reversal | 1,706 | 36 | 3 | 90 |
| ✅ | `pacs.007.001.06` | FI To FI Payment Reversal | 1,742 | 36 | 3 | 93 |
| ✅ | `pacs.007.001.07` | FI To FI Payment Reversal | 1,754 | 36 | 3 | 95 |
| ✅ | `pacs.007.001.08` | FI To FI Payment Reversal | 1,926 | 36 | 3 | 100 |
| ✅ | `pacs.007.001.09` | FI To FI Payment Reversal | 2,773 | 36 | 3 | 166 |
| ✅ | `pacs.007.001.10` | FI To FI Payment Reversal | 2,807 | 34 | 3 | 173 |
| ✅ | `pacs.007.001.11` | FI To FI Payment Reversal | 2,807 | 49 | 18 | 173 |
| ✅ | `pacs.007.001.12` | FI To FI Payment Reversal | 2,812 | 49 | 18 | 174 |
| ✅ | `pacs.007.001.13` | FI To FI Payment Reversal | 2,947 | 51 | 20 | 173 |
| ✅ | `pacs.007.001.14` **latest** | FI To FI Payment Reversal | 2,951 | 51 | 20 | 173 |
| ✅ | `pacs.008.001.01` | FI To FI Customer Credit Transfer | 1,535 | 26 | 3 | 19 |
| ✅ | `pacs.008.001.02` | FI To FI Customer Credit Transfer | 1,249 | 32 | 3 | 64 |
| ✅ | `pacs.008.001.03` | FI To FI Customer Credit Transfer | 1,274 | 32 | 4 | 66 |
| ✅ | `pacs.008.001.04` | FI To FI Customer Credit Transfer | 1,278 | 33 | 5 | 66 |
| ✅ | `pacs.008.001.05` | FI To FI Customer Credit Transfer | 1,467 | 30 | 6 | 72 |
| ✅ | `pacs.008.001.06` | FI To FI Customer Credit Transfer | 1,503 | 30 | 6 | 75 |
| ✅ | `pacs.008.001.07` | FI To FI Customer Credit Transfer | 1,623 | 34 | 7 | 81 |
| ✅ | `pacs.008.001.08` | FI To FI Customer Credit Transfer | 2,316 | 35 | 7 | 137 |
| ✅ | `pacs.008.001.09` | FI To FI Customer Credit Transfer | 2,351 | 35 | 7 | 144 |
| ✅ | `pacs.008.001.10` | FI To FI Customer Credit Transfer | 2,351 | 49 | 21 | 144 |
| ✅ | `pacs.008.001.11` | FI To FI Customer Credit Transfer | 2,356 | 49 | 21 | 145 |
| ✅ | `pacs.008.001.12` | FI To FI Customer Credit Transfer | 2,454 | 49 | 23 | 144 |
| ✅ | `pacs.008.001.13` | FI To FI Customer Credit Transfer | 2,540 | 51 | 23 | 147 |
| ✅ | `pacs.008.001.14` **latest** | FI To FI Customer Credit Transfer | 2,549 | 52 | 23 | 148 |
| ✅ | `pacs.009.001.01` | Financial Institution Credit Transfer | 1,245 | 23 | 2 | 14 |
| ✅ | `pacs.009.001.02` | Financial Institution Credit Transfer | 1,699 | 31 | 4 | 85 |
| ✅ | `pacs.009.001.03` | Financial Institution Credit Transfer | 1,740 | 31 | 5 | 89 |
| ✅ | `pacs.009.001.04` | Financial Institution Credit Transfer | 1,744 | 32 | 6 | 89 |
| ✅ | `pacs.009.001.05` | Financial Institution Credit Transfer | 1,940 | 32 | 6 | 94 |
| ✅ | `pacs.009.001.06` | Financial Institution Credit Transfer | 1,976 | 32 | 6 | 97 |
| ✅ | `pacs.009.001.07` | Financial Institution Credit Transfer | 2,216 | 40 | 8 | 109 |
| ✅ | `pacs.009.001.08` | Financial Institution Credit Transfer | 3,247 | 41 | 8 | 197 |
| ✅ | `pacs.009.001.09` | Financial Institution Credit Transfer | 3,247 | 41 | 8 | 197 |
| ✅ | `pacs.009.001.10` | Financial Institution Credit Transfer | 3,247 | 65 | 32 | 197 |
| ✅ | `pacs.009.001.11` | Financial Institution Credit Transfer | 3,443 | 66 | 36 | 201 |
| ✅ | `pacs.009.001.12` | Financial Institution Credit Transfer | 4,820 | 94 | 51 | 286 |
| ✅ | `pacs.009.001.13` **latest** | Financial Institution Credit Transfer | 4,860 | 96 | 51 | 288 |
| ✅ | `pacs.010.001.02` | Financial Institution Direct Debit | 736 | 12 | 4 | 33 |
| ✅ | `pacs.010.001.03` | Financial Institution Direct Debit | 1,125 | 13 | 4 | 67 |
| ✅ | `pacs.010.001.04` | Financial Institution Direct Debit | 1,125 | 13 | 4 | 67 |
| ✅ | `pacs.010.001.05` | Financial Institution Direct Debit | 1,125 | 20 | 11 | 67 |
| ✅ | `pacs.010.001.06` **latest** | Financial Institution Direct Debit | 1,177 | 20 | 11 | 67 |
| ✅ | `pacs.028.001.01` | FI To FI Payment Status Request | 1,371 | 14 | 2 | 74 |
| ✅ | `pacs.028.001.02` | FI To FI Payment Status Request | 1,543 | 14 | 2 | 79 |
| ✅ | `pacs.028.001.03` | FI To FI Payment Status Request | 2,220 | 14 | 2 | 131 |
| ✅ | `pacs.028.001.04` | FI To FI Payment Status Request | 2,254 | 12 | 2 | 138 |
| ✅ | `pacs.028.001.05` | FI To FI Payment Status Request | 2,254 | 23 | 13 | 138 |
| ✅ | `pacs.028.001.06` | FI To FI Payment Status Request | 2,363 | 25 | 15 | 137 |
| ✅ | `pacs.028.001.07` **latest** | FI To FI Payment Status Request | 2,367 | 25 | 15 | 137 |
| ✅ | `pacs.029.001.01` | Multilateral Settlement Request | 234 | 5 | 4 | 17 |
| ✅ | `pacs.029.001.02` **latest** | Multilateral Settlement Request | 244 | 5 | 4 | 17 |

[All areas](../MessageCoverage.md)
