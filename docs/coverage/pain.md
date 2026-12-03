# pain: Payments Initiation

116 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `pain.001.001.02` | Customer Credit Transfer Initiation | 1,162 | 17 | 15 |
| ✅ | `pain.001.001.03` | Customer Credit Transfer Initiation | 1,005 | 18 | 51 |
| ✅ | `pain.001.001.04` | Customer Credit Transfer Initiation | 1,031 | 19 | 54 |
| ✅ | `pain.001.001.05` | Customer Credit Transfer Initiation | 1,034 | 19 | 56 |
| ✅ | `pain.001.001.06` | Customer Credit Transfer Initiation | 1,182 | 19 | 62 |
| ✅ | `pain.001.001.07` | Customer Credit Transfer Initiation | 1,218 | 19 | 65 |
| ✅ | `pain.001.001.08` | Customer Credit Transfer Initiation | 1,222 | 19 | 65 |
| ✅ | `pain.001.001.09` | Customer Credit Transfer Initiation | 1,689 | 19 | 100 |
| ✅ | `pain.001.001.10` | Customer Credit Transfer Initiation | 1,737 | 19 | 109 |
| ✅ | `pain.001.001.11` | Customer Credit Transfer Initiation | 1,737 | 27 | 109 |
| ✅ | `pain.001.001.12` | Customer Credit Transfer Initiation | 1,808 | 27 | 108 |
| ✅ | `pain.001.001.13` **latest** | Customer Credit Transfer Initiation | 1,817 | 28 | 109 |
| ✅ | `pain.002.001.02` | Payment Status Report | 1,812 | 10 | 19 |
| ✅ | `pain.002.001.03` | Customer Payment Status Report | 1,340 | 22 | 71 |
| ✅ | `pain.002.001.04` | Customer Payment Status Report | 1,364 | 22 | 74 |
| ✅ | `pain.002.001.05` | Customer Payment Status Report | 1,367 | 22 | 76 |
| ✅ | `pain.002.001.06` | Customer Payment Status Report | 1,533 | 22 | 85 |
| ✅ | `pain.002.001.07` | Customer Payment Status Report | 1,569 | 22 | 88 |
| ✅ | `pain.002.001.08` | Customer Payment Status Report | 1,581 | 22 | 90 |
| ✅ | `pain.002.001.09` | Customer Payment Status Report | 1,753 | 22 | 95 |
| ✅ | `pain.002.001.10` | Customer Payment Status Report | 2,598 | 22 | 154 |
| ✅ | `pain.002.001.11` | Customer Payment Status Report | 2,632 | 20 | 161 |
| ✅ | `pain.002.001.12` | Customer Payment Status Report | 2,632 | 31 | 161 |
| ✅ | `pain.002.001.13` | Customer Payment Status Report | 2,637 | 31 | 162 |
| ✅ | `pain.002.001.14` | Customer Payment Status Report | 2,770 | 33 | 161 |
| ✅ | `pain.002.001.15` **latest** | Customer Payment Status Report | 2,774 | 33 | 161 |
| ✅ | `pain.006.001.01` **latest** | Payment Cancellation Request | 1,743 | 7 | 18 |
| ✅ | `pain.007.001.01` | Customer Payment Reversal | 1,512 | 5 | 18 |
| ✅ | `pain.007.001.02` | Customer Payment Reversal | 1,293 | 18 | 69 |
| ✅ | `pain.007.001.03` | Customer Payment Reversal | 1,316 | 18 | 72 |
| ✅ | `pain.007.001.04` | Customer Payment Reversal | 1,319 | 18 | 74 |
| ✅ | `pain.007.001.05` | Customer Payment Reversal | 1,484 | 17 | 83 |
| ✅ | `pain.007.001.06` | Customer Payment Reversal | 1,520 | 17 | 86 |
| ✅ | `pain.007.001.07` | Customer Payment Reversal | 1,532 | 17 | 88 |
| ✅ | `pain.007.001.08` | Customer Payment Reversal | 1,704 | 17 | 93 |
| ✅ | `pain.007.001.09` | Customer Payment Reversal | 2,435 | 17 | 147 |
| ✅ | `pain.007.001.10` | Customer Payment Reversal | 2,469 | 15 | 154 |
| ✅ | `pain.007.001.11` | Customer Payment Reversal | 2,469 | 26 | 154 |
| ✅ | `pain.007.001.12` | Customer Payment Reversal | 2,594 | 28 | 153 |
| ✅ | `pain.007.001.13` **latest** | Customer Payment Reversal | 2,598 | 28 | 153 |
| ✅ | `pain.008.001.01` | Customer Direct Debit Initiation | 1,223 | 8 | 14 |
| ✅ | `pain.008.001.02` | Customer Direct Debit Initiation | 1,089 | 8 | 57 |
| ✅ | `pain.008.001.03` | Customer Direct Debit Initiation | 1,110 | 8 | 60 |
| ✅ | `pain.008.001.04` | Customer Direct Debit Initiation | 1,113 | 8 | 62 |
| ✅ | `pain.008.001.05` | Customer Direct Debit Initiation | 1,279 | 8 | 72 |
| ✅ | `pain.008.001.06` | Customer Direct Debit Initiation | 1,315 | 8 | 75 |
| ✅ | `pain.008.001.07` | Customer Direct Debit Initiation | 1,323 | 8 | 77 |
| ✅ | `pain.008.001.08` | Customer Direct Debit Initiation | 1,820 | 8 | 112 |
| ✅ | `pain.008.001.09` | Customer Direct Debit Initiation | 1,828 | 8 | 114 |
| ✅ | `pain.008.001.10` | Customer Direct Debit Initiation | 1,828 | 16 | 114 |
| ✅ | `pain.008.001.11` | Customer Direct Debit Initiation | 1,911 | 16 | 113 |
| ✅ | `pain.008.001.12` **latest** | Customer Direct Debit Initiation | 1,920 | 17 | 114 |
| ✅ | `pain.009.001.01` | Mandate Initiation Request | 498 | 0 | 25 |
| ✅ | `pain.009.001.02` | Mandate Initiation Request | 503 | 0 | 26 |
| ✅ | `pain.009.001.03` | Mandate Initiation Request | 506 | 0 | 28 |
| ✅ | `pain.009.001.04` | Mandate Initiation Request | 515 | 0 | 30 |
| ✅ | `pain.009.001.05` | Mandate Initiation Request | 547 | 0 | 35 |
| ✅ | `pain.009.001.06` | Mandate Initiation Request | 783 | 0 | 51 |
| ✅ | `pain.009.001.07` | Mandate Initiation Request | 783 | 2 | 51 |
| ✅ | `pain.009.001.08` **latest** | Mandate Initiation Request | 835 | 2 | 52 |
| ✅ | `pain.010.001.01` | Mandate Amendment Request | 915 | 0 | 48 |
| ✅ | `pain.010.001.02` | Mandate Amendment Request | 922 | 0 | 49 |
| ✅ | `pain.010.001.03` | Mandate Amendment Request | 925 | 0 | 51 |
| ✅ | `pain.010.001.04` | Mandate Amendment Request | 943 | 0 | 55 |
| ✅ | `pain.010.001.05` | Mandate Amendment Request | 1,006 | 0 | 65 |
| ✅ | `pain.010.001.06` | Mandate Amendment Request | 1,426 | 0 | 93 |
| ✅ | `pain.010.001.07` | Mandate Amendment Request | 1,426 | 4 | 93 |
| ✅ | `pain.010.001.08` **latest** | Mandate Amendment Request | 1,526 | 4 | 95 |
| ✅ | `pain.011.001.01` | Mandate Cancellation Request | 555 | 0 | 28 |
| ✅ | `pain.011.001.02` | Mandate Cancellation Request | 560 | 0 | 29 |
| ✅ | `pain.011.001.03` | Mandate Cancellation Request | 563 | 0 | 31 |
| ✅ | `pain.011.001.04` | Mandate Cancellation Request | 572 | 0 | 33 |
| ✅ | `pain.011.001.05` | Mandate Cancellation Request | 603 | 0 | 38 |
| ✅ | `pain.011.001.06` | Mandate Cancellation Request | 859 | 0 | 55 |
| ✅ | `pain.011.001.07` | Mandate Cancellation Request | 859 | 2 | 55 |
| ✅ | `pain.011.001.08` **latest** | Mandate Cancellation Request | 920 | 2 | 56 |
| ✅ | `pain.012.001.01` | Mandate Acceptance Report | 513 | 0 | 26 |
| ✅ | `pain.012.001.02` | Mandate Acceptance Report | 518 | 0 | 27 |
| ✅ | `pain.012.001.03` | Mandate Acceptance Report | 521 | 0 | 29 |
| ✅ | `pain.012.001.04` | Mandate Acceptance Report | 530 | 0 | 31 |
| ✅ | `pain.012.001.05` | Mandate Acceptance Report | 560 | 1 | 36 |
| ✅ | `pain.012.001.06` | Mandate Acceptance Report | 796 | 1 | 52 |
| ✅ | `pain.012.001.07` | Mandate Acceptance Report | 796 | 3 | 52 |
| ✅ | `pain.012.001.08` **latest** | Mandate Acceptance Report | 852 | 3 | 53 |
| ✅ | `pain.013.001.01` | Creditor Payment Activation Request | 804 | 9 | 38 |
| ✅ | `pain.013.001.02` | Creditor Payment Activation Request | 822 | 9 | 42 |
| ✅ | `pain.013.001.03` | Creditor Payment Activation Request | 825 | 9 | 42 |
| ✅ | `pain.013.001.04` | Creditor Payment Activation Request | 973 | 9 | 48 |
| ✅ | `pain.013.001.05` | Creditor Payment Activation Request | 1,009 | 9 | 51 |
| ✅ | `pain.013.001.06` | Creditor Payment Activation Request | 1,013 | 9 | 51 |
| ✅ | `pain.013.001.07` | Creditor Payment Activation Request | 1,518 | 9 | 81 |
| ✅ | `pain.013.001.08` | Creditor Payment Activation Request | 1,561 | 9 | 90 |
| ✅ | `pain.013.001.09` | Creditor Payment Activation Request | 1,561 | 11 | 90 |
| ✅ | `pain.013.001.10` | Creditor Payment Activation Request | 1,679 | 14 | 99 |
| ✅ | `pain.013.001.11` | Creditor Payment Activation Request | 1,747 | 14 | 97 |
| ✅ | `pain.013.001.12` **latest** | Creditor Payment Activation Request | 1,756 | 15 | 98 |
| ✅ | `pain.014.001.01` | Creditor Payment Activation Request Status Report | 1,238 | 22 | 62 |
| ✅ | `pain.014.001.02` | Creditor Payment Activation Request Status Report | 1,248 | 22 | 63 |
| ✅ | `pain.014.001.03` | Creditor Payment Activation Request Status Report | 801 | 12 | 42 |
| ✅ | `pain.014.001.04` | Creditor Payment Activation Request Status Report | 801 | 12 | 42 |
| ✅ | `pain.014.001.05` | Creditor Payment Activation Request Status Report | 995 | 12 | 52 |
| ✅ | `pain.014.001.06` | Creditor Payment Activation Request Status Report | 999 | 12 | 52 |
| ✅ | `pain.014.001.07` | Creditor Payment Activation Request Status Report | 1,594 | 12 | 86 |
| ✅ | `pain.014.001.08` | Creditor Payment Activation Request Status Report | 1,629 | 12 | 93 |
| ✅ | `pain.014.001.09` | Creditor Payment Activation Request Status Report | 1,629 | 14 | 93 |
| ✅ | `pain.014.001.10` | Creditor Payment Activation Request Status Report | 1,747 | 16 | 103 |
| ✅ | `pain.014.001.11` | Creditor Payment Activation Request Status Report | 1,819 | 16 | 102 |
| ✅ | `pain.014.001.12` **latest** | Creditor Payment Activation Request Status Report | 1,823 | 16 | 102 |
| ✅ | `pain.017.001.01` | Mandate Copy Request | 557 | 0 | 36 |
| ✅ | `pain.017.001.02` | Mandate Copy Request | 793 | 0 | 52 |
| ✅ | `pain.017.001.03` | Mandate Copy Request | 793 | 2 | 52 |
| ✅ | `pain.017.001.04` **latest** | Mandate Copy Request | 849 | 2 | 53 |
| ✅ | `pain.018.001.01` | Mandate Suspension Request | 605 | 0 | 38 |
| ✅ | `pain.018.001.02` | Mandate Suspension Request | 861 | 0 | 55 |
| ✅ | `pain.018.001.03` | Mandate Suspension Request | 861 | 2 | 55 |
| ✅ | `pain.018.001.04` **latest** | Mandate Suspension Request | 922 | 2 | 56 |

[All areas](../MessageCoverage.md)
