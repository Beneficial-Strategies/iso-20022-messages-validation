# pain: Payments Initiation

116 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `pain.001.001.02` | Customer Credit Transfer Initiation | 1,162 | 17 | 7 | 15 |
| ✅ | `pain.001.001.03` | Customer Credit Transfer Initiation | 1,005 | 18 | 7 | 51 |
| ✅ | `pain.001.001.04` | Customer Credit Transfer Initiation | 1,031 | 19 | 8 | 53 |
| ✅ | `pain.001.001.05` | Customer Credit Transfer Initiation | 1,035 | 20 | 9 | 53 |
| ✅ | `pain.001.001.06` | Customer Credit Transfer Initiation | 1,183 | 20 | 9 | 59 |
| ✅ | `pain.001.001.07` | Customer Credit Transfer Initiation | 1,219 | 20 | 9 | 62 |
| ✅ | `pain.001.001.08` | Customer Credit Transfer Initiation | 1,223 | 20 | 9 | 62 |
| ✅ | `pain.001.001.09` | Customer Credit Transfer Initiation | 1,690 | 20 | 9 | 97 |
| ✅ | `pain.001.001.10` | Customer Credit Transfer Initiation | 1,738 | 20 | 9 | 106 |
| ✅ | `pain.001.001.11` | Customer Credit Transfer Initiation | 1,738 | 28 | 17 | 106 |
| ✅ | `pain.001.001.12` | Customer Credit Transfer Initiation | 1,809 | 28 | 19 | 105 |
| ✅ | `pain.001.001.13` **latest** | Customer Credit Transfer Initiation | 1,818 | 29 | 19 | 106 |
| ✅ | `pain.002.001.02` | Payment Status Report | 1,812 | 10 | 1 | 19 |
| ✅ | `pain.002.001.03` | Customer Payment Status Report | 1,340 | 22 | 1 | 71 |
| ✅ | `pain.002.001.04` | Customer Payment Status Report | 1,364 | 22 | 2 | 73 |
| ✅ | `pain.002.001.05` | Customer Payment Status Report | 1,368 | 23 | 3 | 73 |
| ✅ | `pain.002.001.06` | Customer Payment Status Report | 1,534 | 23 | 3 | 82 |
| ✅ | `pain.002.001.07` | Customer Payment Status Report | 1,570 | 23 | 3 | 85 |
| ✅ | `pain.002.001.08` | Customer Payment Status Report | 1,582 | 23 | 3 | 87 |
| ✅ | `pain.002.001.09` | Customer Payment Status Report | 1,754 | 23 | 3 | 92 |
| ✅ | `pain.002.001.10` | Customer Payment Status Report | 2,599 | 23 | 3 | 151 |
| ✅ | `pain.002.001.11` | Customer Payment Status Report | 2,633 | 21 | 3 | 158 |
| ✅ | `pain.002.001.12` | Customer Payment Status Report | 2,633 | 32 | 14 | 158 |
| ✅ | `pain.002.001.13` | Customer Payment Status Report | 2,638 | 32 | 14 | 159 |
| ✅ | `pain.002.001.14` | Customer Payment Status Report | 2,771 | 34 | 16 | 158 |
| ✅ | `pain.002.001.15` **latest** | Customer Payment Status Report | 2,775 | 34 | 16 | 158 |
| ✅ | `pain.006.001.01` **latest** | Payment Cancellation Request | 1,743 | 7 | 1 | 18 |
| ✅ | `pain.007.001.01` | Customer Payment Reversal | 1,512 | 5 | 1 | 18 |
| ✅ | `pain.007.001.02` | Customer Payment Reversal | 1,293 | 18 | 1 | 69 |
| ✅ | `pain.007.001.03` | Customer Payment Reversal | 1,316 | 18 | 2 | 71 |
| ✅ | `pain.007.001.04` | Customer Payment Reversal | 1,320 | 19 | 3 | 71 |
| ✅ | `pain.007.001.05` | Customer Payment Reversal | 1,485 | 18 | 4 | 80 |
| ✅ | `pain.007.001.06` | Customer Payment Reversal | 1,521 | 18 | 4 | 83 |
| ✅ | `pain.007.001.07` | Customer Payment Reversal | 1,533 | 18 | 4 | 85 |
| ✅ | `pain.007.001.08` | Customer Payment Reversal | 1,705 | 18 | 4 | 90 |
| ✅ | `pain.007.001.09` | Customer Payment Reversal | 2,436 | 18 | 4 | 144 |
| ✅ | `pain.007.001.10` | Customer Payment Reversal | 2,470 | 16 | 4 | 151 |
| ✅ | `pain.007.001.11` | Customer Payment Reversal | 2,470 | 27 | 15 | 151 |
| ✅ | `pain.007.001.12` | Customer Payment Reversal | 2,595 | 29 | 17 | 150 |
| ✅ | `pain.007.001.13` **latest** | Customer Payment Reversal | 2,599 | 29 | 17 | 150 |
| ✅ | `pain.008.001.01` | Customer Direct Debit Initiation | 1,223 | 8 | 3 | 14 |
| ✅ | `pain.008.001.02` | Customer Direct Debit Initiation | 1,089 | 8 | 3 | 57 |
| ✅ | `pain.008.001.03` | Customer Direct Debit Initiation | 1,110 | 8 | 4 | 59 |
| ✅ | `pain.008.001.04` | Customer Direct Debit Initiation | 1,114 | 9 | 5 | 59 |
| ✅ | `pain.008.001.05` | Customer Direct Debit Initiation | 1,280 | 9 | 5 | 69 |
| ✅ | `pain.008.001.06` | Customer Direct Debit Initiation | 1,316 | 9 | 5 | 72 |
| ✅ | `pain.008.001.07` | Customer Direct Debit Initiation | 1,324 | 9 | 5 | 74 |
| ✅ | `pain.008.001.08` | Customer Direct Debit Initiation | 1,821 | 9 | 5 | 109 |
| ✅ | `pain.008.001.09` | Customer Direct Debit Initiation | 1,829 | 9 | 5 | 111 |
| ✅ | `pain.008.001.10` | Customer Direct Debit Initiation | 1,829 | 17 | 13 | 111 |
| ✅ | `pain.008.001.11` | Customer Direct Debit Initiation | 1,912 | 17 | 15 | 110 |
| ✅ | `pain.008.001.12` **latest** | Customer Direct Debit Initiation | 1,921 | 18 | 15 | 111 |
| ✅ | `pain.009.001.01` | Mandate Initiation Request | 498 | 0 | 2 | 25 |
| ✅ | `pain.009.001.02` | Mandate Initiation Request | 503 | 0 | 3 | 25 |
| ✅ | `pain.009.001.03` | Mandate Initiation Request | 507 | 1 | 4 | 25 |
| ✅ | `pain.009.001.04` | Mandate Initiation Request | 516 | 1 | 4 | 27 |
| ✅ | `pain.009.001.05` | Mandate Initiation Request | 548 | 1 | 4 | 32 |
| ✅ | `pain.009.001.06` | Mandate Initiation Request | 784 | 1 | 4 | 48 |
| ✅ | `pain.009.001.07` | Mandate Initiation Request | 784 | 3 | 6 | 48 |
| ✅ | `pain.009.001.08` **latest** | Mandate Initiation Request | 836 | 3 | 6 | 49 |
| ✅ | `pain.010.001.01` | Mandate Amendment Request | 915 | 0 | 2 | 48 |
| ✅ | `pain.010.001.02` | Mandate Amendment Request | 922 | 0 | 3 | 48 |
| ✅ | `pain.010.001.03` | Mandate Amendment Request | 926 | 1 | 4 | 48 |
| ✅ | `pain.010.001.04` | Mandate Amendment Request | 944 | 1 | 4 | 52 |
| ✅ | `pain.010.001.05` | Mandate Amendment Request | 1,007 | 1 | 4 | 62 |
| ✅ | `pain.010.001.06` | Mandate Amendment Request | 1,427 | 1 | 4 | 90 |
| ✅ | `pain.010.001.07` | Mandate Amendment Request | 1,427 | 5 | 8 | 90 |
| ✅ | `pain.010.001.08` **latest** | Mandate Amendment Request | 1,527 | 5 | 10 | 92 |
| ✅ | `pain.011.001.01` | Mandate Cancellation Request | 555 | 0 | 0 | 28 |
| ✅ | `pain.011.001.02` | Mandate Cancellation Request | 560 | 0 | 1 | 28 |
| ✅ | `pain.011.001.03` | Mandate Cancellation Request | 564 | 1 | 2 | 28 |
| ✅ | `pain.011.001.04` | Mandate Cancellation Request | 573 | 1 | 2 | 30 |
| ✅ | `pain.011.001.05` | Mandate Cancellation Request | 604 | 1 | 2 | 35 |
| ✅ | `pain.011.001.06` | Mandate Cancellation Request | 860 | 1 | 2 | 52 |
| ✅ | `pain.011.001.07` | Mandate Cancellation Request | 860 | 3 | 4 | 52 |
| ✅ | `pain.011.001.08` **latest** | Mandate Cancellation Request | 921 | 3 | 6 | 53 |
| ✅ | `pain.012.001.01` | Mandate Acceptance Report | 513 | 0 | 0 | 26 |
| ✅ | `pain.012.001.02` | Mandate Acceptance Report | 518 | 0 | 1 | 26 |
| ✅ | `pain.012.001.03` | Mandate Acceptance Report | 522 | 1 | 2 | 26 |
| ✅ | `pain.012.001.04` | Mandate Acceptance Report | 531 | 1 | 2 | 28 |
| ✅ | `pain.012.001.05` | Mandate Acceptance Report | 561 | 2 | 2 | 33 |
| ✅ | `pain.012.001.06` | Mandate Acceptance Report | 797 | 2 | 2 | 49 |
| ✅ | `pain.012.001.07` | Mandate Acceptance Report | 797 | 4 | 4 | 49 |
| ✅ | `pain.012.001.08` **latest** | Mandate Acceptance Report | 853 | 4 | 6 | 50 |
| ✅ | `pain.013.001.01` | Creditor Payment Activation Request | 804 | 9 | 7 | 38 |
| ✅ | `pain.013.001.02` | Creditor Payment Activation Request | 822 | 9 | 8 | 41 |
| ✅ | `pain.013.001.03` | Creditor Payment Activation Request | 826 | 10 | 9 | 39 |
| ✅ | `pain.013.001.04` | Creditor Payment Activation Request | 974 | 10 | 9 | 45 |
| ✅ | `pain.013.001.05` | Creditor Payment Activation Request | 1,010 | 10 | 9 | 48 |
| ✅ | `pain.013.001.06` | Creditor Payment Activation Request | 1,014 | 10 | 9 | 48 |
| ✅ | `pain.013.001.07` | Creditor Payment Activation Request | 1,519 | 10 | 9 | 78 |
| ✅ | `pain.013.001.08` | Creditor Payment Activation Request | 1,562 | 10 | 9 | 87 |
| ✅ | `pain.013.001.09` | Creditor Payment Activation Request | 1,562 | 12 | 11 | 87 |
| ✅ | `pain.013.001.10` | Creditor Payment Activation Request | 1,680 | 15 | 13 | 96 |
| ✅ | `pain.013.001.11` | Creditor Payment Activation Request | 1,748 | 15 | 15 | 94 |
| ✅ | `pain.013.001.12` **latest** | Creditor Payment Activation Request | 1,757 | 16 | 15 | 95 |
| ✅ | `pain.014.001.01` | Creditor Payment Activation Request Status Report | 1,238 | 22 | 1 | 62 |
| ✅ | `pain.014.001.02` | Creditor Payment Activation Request Status Report | 1,248 | 22 | 2 | 62 |
| ✅ | `pain.014.001.03` | Creditor Payment Activation Request Status Report | 802 | 13 | 3 | 39 |
| ✅ | `pain.014.001.04` | Creditor Payment Activation Request Status Report | 802 | 13 | 3 | 39 |
| ✅ | `pain.014.001.05` | Creditor Payment Activation Request Status Report | 996 | 13 | 3 | 49 |
| ✅ | `pain.014.001.06` | Creditor Payment Activation Request Status Report | 1,000 | 13 | 3 | 49 |
| ✅ | `pain.014.001.07` | Creditor Payment Activation Request Status Report | 1,595 | 13 | 3 | 83 |
| ✅ | `pain.014.001.08` | Creditor Payment Activation Request Status Report | 1,630 | 13 | 3 | 90 |
| ✅ | `pain.014.001.09` | Creditor Payment Activation Request Status Report | 1,630 | 15 | 5 | 90 |
| ✅ | `pain.014.001.10` | Creditor Payment Activation Request Status Report | 1,748 | 17 | 7 | 100 |
| ✅ | `pain.014.001.11` | Creditor Payment Activation Request Status Report | 1,820 | 17 | 9 | 99 |
| ✅ | `pain.014.001.12` **latest** | Creditor Payment Activation Request Status Report | 1,824 | 17 | 9 | 99 |
| ✅ | `pain.017.001.01` | Mandate Copy Request | 558 | 1 | 2 | 33 |
| ✅ | `pain.017.001.02` | Mandate Copy Request | 794 | 1 | 2 | 49 |
| ✅ | `pain.017.001.03` | Mandate Copy Request | 794 | 3 | 4 | 49 |
| ✅ | `pain.017.001.04` **latest** | Mandate Copy Request | 850 | 3 | 6 | 50 |
| ✅ | `pain.018.001.01` | Mandate Suspension Request | 606 | 1 | 2 | 35 |
| ✅ | `pain.018.001.02` | Mandate Suspension Request | 862 | 1 | 2 | 52 |
| ✅ | `pain.018.001.03` | Mandate Suspension Request | 862 | 3 | 4 | 52 |
| ✅ | `pain.018.001.04` **latest** | Mandate Suspension Request | 923 | 3 | 6 | 53 |

[All areas](../MessageCoverage.md)
