# pacs: Payments Clearing and Settlement

98 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `pacs.002.001.02` | Payment Status Report | 1,835 | 14 | 1 | 0 |
| ✅ | `pacs.002.001.03` | FI To FI Payment Status Report | 1,343 | 17 | 1 | 0 |
| ✅ | `pacs.002.001.04` | FI To FI Payment Status Report | 1,369 | 17 | 2 | 0 |
| ✅ | `pacs.002.001.05` | FI To FI Payment Status Report | 1,373 | 18 | 3 | 0 |
| ✅ | `pacs.002.001.06` | FI To FI Payment Status Report | 1,555 | 21 | 3 | 0 |
| ✅ | `pacs.002.001.07` | FI To FI Payment Status Report | 1,594 | 21 | 3 | 0 |
| ✅ | `pacs.002.001.08` | FI To FI Payment Status Report | 1,608 | 21 | 3 | 0 |
| ✅ | `pacs.002.001.09` | FI To FI Payment Status Report | 1,785 | 21 | 3 | 0 |
| ✅ | `pacs.002.001.10` | FI To FI Payment Status Report | 2,589 | 21 | 3 | 0 |
| ✅ | `pacs.002.001.11` | FI To FI Payment Status Report | 2,630 | 19 | 3 | 0 |
| ✅ | `pacs.002.001.12` | FI To FI Payment Status Report | 2,634 | 30 | 14 | 0 |
| ✅ | `pacs.002.001.13` | FI To FI Payment Status Report | 2,645 | 30 | 14 | 0 |
| ✅ | `pacs.002.001.14` | FI To FI Payment Status Report | 2,767 | 32 | 16 | 0 |
| ✅ | `pacs.002.001.15` | FI To FI Payment Status Report | 2,768 | 32 | 16 | 0 |
| ✅ | `pacs.002.001.16` **latest** | FI To FI Payment Status Report | 2,772 | 32 | 16 | 0 |
| ✅ | `pacs.003.001.01` | FI To FI Customer Direct Debit | 1,585 | 19 | 2 | 0 |
| ✅ | `pacs.003.001.02` | FI To FI Customer Direct Debit | 1,345 | 22 | 2 | 0 |
| ✅ | `pacs.003.001.03` | FI To FI Customer Direct Debit | 1,371 | 22 | 3 | 0 |
| ✅ | `pacs.003.001.04` | FI To FI Customer Direct Debit | 1,375 | 23 | 4 | 0 |
| ✅ | `pacs.003.001.05` | FI To FI Customer Direct Debit | 1,551 | 22 | 5 | 0 |
| ✅ | `pacs.003.001.06` | FI To FI Customer Direct Debit | 1,590 | 22 | 5 | 0 |
| ✅ | `pacs.003.001.07` | FI To FI Customer Direct Debit | 1,600 | 22 | 5 | 0 |
| ✅ | `pacs.003.001.08` | FI To FI Customer Direct Debit | 2,281 | 23 | 5 | 0 |
| ✅ | `pacs.003.001.09` | FI To FI Customer Direct Debit | 2,281 | 34 | 16 | 0 |
| ✅ | `pacs.003.001.10` | FI To FI Customer Direct Debit | 2,287 | 34 | 16 | 0 |
| ✅ | `pacs.003.001.11` | FI To FI Customer Direct Debit | 2,378 | 34 | 18 | 0 |
| ✅ | `pacs.003.001.12` **latest** | FI To FI Customer Direct Debit | 2,388 | 35 | 18 | 0 |
| ✅ | `pacs.004.001.01` | Payment Return | 1,876 | 25 | 1 | 0 |
| ✅ | `pacs.004.001.02` | Payment Return | 1,588 | 37 | 1 | 0 |
| ✅ | `pacs.004.001.03` | Payment Return | 1,618 | 37 | 2 | 0 |
| ✅ | `pacs.004.001.04` | Payment Return | 1,622 | 38 | 3 | 0 |
| ✅ | `pacs.004.001.05` | Payment Return | 1,798 | 38 | 3 | 0 |
| ✅ | `pacs.004.001.06` | Payment Return | 1,837 | 38 | 3 | 0 |
| ✅ | `pacs.004.001.07` | Payment Return | 1,851 | 38 | 3 | 0 |
| ✅ | `pacs.004.001.08` | Payment Return | 2,808 | 38 | 3 | 0 |
| ✅ | `pacs.004.001.09` | Payment Return | 4,190 | 38 | 3 | 0 |
| ✅ | `pacs.004.001.10` | Payment Return | 6,125 | 52 | 7 | 0 |
| ✅ | `pacs.004.001.11` | Payment Return | 6,164 | 88 | 42 | 0 |
| ✅ | `pacs.004.001.12` | Payment Return | 6,170 | 88 | 42 | 0 |
| ✅ | `pacs.004.001.13` | Payment Return | 6,454 | 90 | 46 | 0 |
| ✅ | `pacs.004.001.14` | Payment Return | 7,987 | 116 | 62 | 0 |
| ✅ | `pacs.004.001.15` **latest** | Payment Return | 7,997 | 116 | 62 | 0 |
| ✅ | `pacs.006.001.01` **latest** | Payment Cancellation Request | 1,764 | 10 | 1 | 0 |
| ✅ | `pacs.007.001.01` | FI To FI Payment Reversal | 1,870 | 22 | 1 | 0 |
| ✅ | `pacs.007.001.02` | FI To FI Payment Reversal | 1,581 | 34 | 1 | 0 |
| ✅ | `pacs.007.001.03` | FI To FI Payment Reversal | 1,611 | 34 | 2 | 0 |
| ✅ | `pacs.007.001.04` | FI To FI Payment Reversal | 1,615 | 35 | 3 | 0 |
| ✅ | `pacs.007.001.05` | FI To FI Payment Reversal | 1,796 | 36 | 3 | 0 |
| ✅ | `pacs.007.001.06` | FI To FI Payment Reversal | 1,835 | 36 | 3 | 0 |
| ✅ | `pacs.007.001.07` | FI To FI Payment Reversal | 1,849 | 36 | 3 | 0 |
| ✅ | `pacs.007.001.08` | FI To FI Payment Reversal | 2,026 | 36 | 3 | 0 |
| ✅ | `pacs.007.001.09` | FI To FI Payment Reversal | 2,939 | 36 | 3 | 0 |
| ✅ | `pacs.007.001.10` | FI To FI Payment Reversal | 2,980 | 34 | 3 | 0 |
| ✅ | `pacs.007.001.11` | FI To FI Payment Reversal | 2,980 | 49 | 18 | 0 |
| ✅ | `pacs.007.001.12` | FI To FI Payment Reversal | 2,986 | 49 | 18 | 0 |
| ✅ | `pacs.007.001.13` | FI To FI Payment Reversal | 3,120 | 51 | 20 | 0 |
| ✅ | `pacs.007.001.14` **latest** | FI To FI Payment Reversal | 3,124 | 51 | 20 | 0 |
| ✅ | `pacs.008.001.01` | FI To FI Customer Credit Transfer | 1,554 | 26 | 3 | 0 |
| ✅ | `pacs.008.001.02` | FI To FI Customer Credit Transfer | 1,313 | 32 | 3 | 0 |
| ✅ | `pacs.008.001.03` | FI To FI Customer Credit Transfer | 1,340 | 32 | 4 | 0 |
| ✅ | `pacs.008.001.04` | FI To FI Customer Credit Transfer | 1,344 | 33 | 5 | 0 |
| ✅ | `pacs.008.001.05` | FI To FI Customer Credit Transfer | 1,539 | 30 | 6 | 0 |
| ✅ | `pacs.008.001.06` | FI To FI Customer Credit Transfer | 1,578 | 30 | 6 | 0 |
| ✅ | `pacs.008.001.07` | FI To FI Customer Credit Transfer | 1,704 | 34 | 7 | 0 |
| ✅ | `pacs.008.001.08` | FI To FI Customer Credit Transfer | 2,453 | 35 | 7 | 0 |
| ✅ | `pacs.008.001.09` | FI To FI Customer Credit Transfer | 2,495 | 35 | 7 | 0 |
| ✅ | `pacs.008.001.10` | FI To FI Customer Credit Transfer | 2,495 | 49 | 21 | 0 |
| ✅ | `pacs.008.001.11` | FI To FI Customer Credit Transfer | 2,501 | 49 | 21 | 0 |
| ✅ | `pacs.008.001.12` | FI To FI Customer Credit Transfer | 2,598 | 49 | 23 | 0 |
| ✅ | `pacs.008.001.13` | FI To FI Customer Credit Transfer | 2,687 | 51 | 23 | 0 |
| ✅ | `pacs.008.001.14` **latest** | FI To FI Customer Credit Transfer | 2,697 | 52 | 23 | 0 |
| ✅ | `pacs.009.001.01` | Financial Institution Credit Transfer | 1,259 | 23 | 2 | 0 |
| ✅ | `pacs.009.001.02` | Financial Institution Credit Transfer | 1,784 | 31 | 4 | 0 |
| ✅ | `pacs.009.001.03` | Financial Institution Credit Transfer | 1,829 | 31 | 5 | 0 |
| ✅ | `pacs.009.001.04` | Financial Institution Credit Transfer | 1,833 | 32 | 6 | 0 |
| ✅ | `pacs.009.001.05` | Financial Institution Credit Transfer | 2,034 | 32 | 6 | 0 |
| ✅ | `pacs.009.001.06` | Financial Institution Credit Transfer | 2,073 | 32 | 6 | 0 |
| ✅ | `pacs.009.001.07` | Financial Institution Credit Transfer | 2,325 | 40 | 8 | 0 |
| ✅ | `pacs.009.001.08` | Financial Institution Credit Transfer | 3,444 | 41 | 8 | 0 |
| ✅ | `pacs.009.001.09` | Financial Institution Credit Transfer | 3,444 | 41 | 8 | 0 |
| ✅ | `pacs.009.001.10` | Financial Institution Credit Transfer | 3,444 | 65 | 32 | 0 |
| ✅ | `pacs.009.001.11` | Financial Institution Credit Transfer | 3,644 | 66 | 36 | 0 |
| ✅ | `pacs.009.001.12` | Financial Institution Credit Transfer | 5,106 | 94 | 51 | 0 |
| ✅ | `pacs.009.001.13` **latest** | Financial Institution Credit Transfer | 5,148 | 96 | 51 | 0 |
| ✅ | `pacs.010.001.02` | Financial Institution Direct Debit | 769 | 12 | 4 | 0 |
| ✅ | `pacs.010.001.03` | Financial Institution Direct Debit | 1,192 | 13 | 4 | 0 |
| ✅ | `pacs.010.001.04` | Financial Institution Direct Debit | 1,192 | 13 | 4 | 0 |
| ✅ | `pacs.010.001.05` | Financial Institution Direct Debit | 1,192 | 20 | 11 | 0 |
| ✅ | `pacs.010.001.06` **latest** | Financial Institution Direct Debit | 1,244 | 20 | 11 | 0 |
| ✅ | `pacs.028.001.01` | FI To FI Payment Status Request | 1,445 | 14 | 2 | 0 |
| ✅ | `pacs.028.001.02` | FI To FI Payment Status Request | 1,622 | 14 | 2 | 0 |
| ✅ | `pacs.028.001.03` | FI To FI Payment Status Request | 2,351 | 14 | 2 | 0 |
| ✅ | `pacs.028.001.04` | FI To FI Payment Status Request | 2,392 | 12 | 2 | 0 |
| ✅ | `pacs.028.001.05` | FI To FI Payment Status Request | 2,392 | 23 | 13 | 0 |
| ✅ | `pacs.028.001.06` | FI To FI Payment Status Request | 2,500 | 25 | 15 | 0 |
| ✅ | `pacs.028.001.07` **latest** | FI To FI Payment Status Request | 2,504 | 25 | 15 | 0 |
| ✅ | `pacs.029.001.01` | Multilateral Settlement Request | 251 | 5 | 4 | 0 |
| ✅ | `pacs.029.001.02` **latest** | Multilateral Settlement Request | 261 | 5 | 4 | 0 |

[All areas](../MessageCoverage.md)
