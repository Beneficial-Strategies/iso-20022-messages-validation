# pain: Payments Initiation

116 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `pain.001.001.02` | Customer Credit Transfer Initiation | 1,177 | 17 | 7 | 0 |
| ✅ | `pain.001.001.03` | Customer Credit Transfer Initiation | 1,056 | 18 | 7 | 0 |
| ✅ | `pain.001.001.04` | Customer Credit Transfer Initiation | 1,084 | 19 | 8 | 0 |
| ✅ | `pain.001.001.05` | Customer Credit Transfer Initiation | 1,088 | 20 | 9 | 0 |
| ✅ | `pain.001.001.06` | Customer Credit Transfer Initiation | 1,242 | 20 | 9 | 0 |
| ✅ | `pain.001.001.07` | Customer Credit Transfer Initiation | 1,281 | 20 | 9 | 0 |
| ✅ | `pain.001.001.08` | Customer Credit Transfer Initiation | 1,285 | 20 | 9 | 0 |
| ✅ | `pain.001.001.09` | Customer Credit Transfer Initiation | 1,787 | 20 | 9 | 0 |
| ✅ | `pain.001.001.10` | Customer Credit Transfer Initiation | 1,844 | 20 | 9 | 0 |
| ✅ | `pain.001.001.11` | Customer Credit Transfer Initiation | 1,844 | 28 | 17 | 0 |
| ✅ | `pain.001.001.12` | Customer Credit Transfer Initiation | 1,914 | 28 | 19 | 0 |
| ✅ | `pain.001.001.13` **latest** | Customer Credit Transfer Initiation | 1,924 | 29 | 19 | 0 |
| ✅ | `pain.002.001.02` | Payment Status Report | 1,831 | 10 | 1 | 0 |
| ✅ | `pain.002.001.03` | Customer Payment Status Report | 1,411 | 22 | 1 | 0 |
| ✅ | `pain.002.001.04` | Customer Payment Status Report | 1,437 | 22 | 2 | 0 |
| ✅ | `pain.002.001.05` | Customer Payment Status Report | 1,441 | 23 | 3 | 0 |
| ✅ | `pain.002.001.06` | Customer Payment Status Report | 1,616 | 23 | 3 | 0 |
| ✅ | `pain.002.001.07` | Customer Payment Status Report | 1,655 | 23 | 3 | 0 |
| ✅ | `pain.002.001.08` | Customer Payment Status Report | 1,669 | 23 | 3 | 0 |
| ✅ | `pain.002.001.09` | Customer Payment Status Report | 1,846 | 23 | 3 | 0 |
| ✅ | `pain.002.001.10` | Customer Payment Status Report | 2,750 | 23 | 3 | 0 |
| ✅ | `pain.002.001.11` | Customer Payment Status Report | 2,791 | 21 | 3 | 0 |
| ✅ | `pain.002.001.12` | Customer Payment Status Report | 2,791 | 32 | 14 | 0 |
| ✅ | `pain.002.001.13` | Customer Payment Status Report | 2,797 | 32 | 14 | 0 |
| ✅ | `pain.002.001.14` | Customer Payment Status Report | 2,929 | 34 | 16 | 0 |
| ✅ | `pain.002.001.15` **latest** | Customer Payment Status Report | 2,933 | 34 | 16 | 0 |
| ✅ | `pain.006.001.01` **latest** | Payment Cancellation Request | 1,761 | 7 | 1 | 0 |
| ✅ | `pain.007.001.01` | Customer Payment Reversal | 1,530 | 5 | 1 | 0 |
| ✅ | `pain.007.001.02` | Customer Payment Reversal | 1,362 | 18 | 1 | 0 |
| ✅ | `pain.007.001.03` | Customer Payment Reversal | 1,387 | 18 | 2 | 0 |
| ✅ | `pain.007.001.04` | Customer Payment Reversal | 1,391 | 19 | 3 | 0 |
| ✅ | `pain.007.001.05` | Customer Payment Reversal | 1,565 | 18 | 4 | 0 |
| ✅ | `pain.007.001.06` | Customer Payment Reversal | 1,604 | 18 | 4 | 0 |
| ✅ | `pain.007.001.07` | Customer Payment Reversal | 1,618 | 18 | 4 | 0 |
| ✅ | `pain.007.001.08` | Customer Payment Reversal | 1,795 | 18 | 4 | 0 |
| ✅ | `pain.007.001.09` | Customer Payment Reversal | 2,580 | 18 | 4 | 0 |
| ✅ | `pain.007.001.10` | Customer Payment Reversal | 2,621 | 16 | 4 | 0 |
| ✅ | `pain.007.001.11` | Customer Payment Reversal | 2,621 | 27 | 15 | 0 |
| ✅ | `pain.007.001.12` | Customer Payment Reversal | 2,745 | 29 | 17 | 0 |
| ✅ | `pain.007.001.13` **latest** | Customer Payment Reversal | 2,749 | 29 | 17 | 0 |
| ✅ | `pain.008.001.01` | Customer Direct Debit Initiation | 1,237 | 8 | 3 | 0 |
| ✅ | `pain.008.001.02` | Customer Direct Debit Initiation | 1,146 | 8 | 3 | 0 |
| ✅ | `pain.008.001.03` | Customer Direct Debit Initiation | 1,169 | 8 | 4 | 0 |
| ✅ | `pain.008.001.04` | Customer Direct Debit Initiation | 1,173 | 9 | 5 | 0 |
| ✅ | `pain.008.001.05` | Customer Direct Debit Initiation | 1,349 | 9 | 5 | 0 |
| ✅ | `pain.008.001.06` | Customer Direct Debit Initiation | 1,388 | 9 | 5 | 0 |
| ✅ | `pain.008.001.07` | Customer Direct Debit Initiation | 1,398 | 9 | 5 | 0 |
| ✅ | `pain.008.001.08` | Customer Direct Debit Initiation | 1,930 | 9 | 5 | 0 |
| ✅ | `pain.008.001.09` | Customer Direct Debit Initiation | 1,940 | 9 | 5 | 0 |
| ✅ | `pain.008.001.10` | Customer Direct Debit Initiation | 1,940 | 17 | 13 | 0 |
| ✅ | `pain.008.001.11` | Customer Direct Debit Initiation | 2,022 | 17 | 15 | 0 |
| ✅ | `pain.008.001.12` **latest** | Customer Direct Debit Initiation | 2,032 | 18 | 15 | 0 |
| ✅ | `pain.009.001.01` | Mandate Initiation Request | 523 | 0 | 2 | 0 |
| ✅ | `pain.009.001.02` | Mandate Initiation Request | 528 | 0 | 3 | 0 |
| ✅ | `pain.009.001.03` | Mandate Initiation Request | 532 | 1 | 4 | 0 |
| ✅ | `pain.009.001.04` | Mandate Initiation Request | 543 | 1 | 4 | 0 |
| ✅ | `pain.009.001.05` | Mandate Initiation Request | 580 | 1 | 4 | 0 |
| ✅ | `pain.009.001.06` | Mandate Initiation Request | 832 | 1 | 4 | 0 |
| ✅ | `pain.009.001.07` | Mandate Initiation Request | 832 | 3 | 6 | 0 |
| ✅ | `pain.009.001.08` **latest** | Mandate Initiation Request | 885 | 3 | 6 | 0 |
| ✅ | `pain.010.001.01` | Mandate Amendment Request | 963 | 0 | 2 | 0 |
| ✅ | `pain.010.001.02` | Mandate Amendment Request | 970 | 0 | 3 | 0 |
| ✅ | `pain.010.001.03` | Mandate Amendment Request | 974 | 1 | 4 | 0 |
| ✅ | `pain.010.001.04` | Mandate Amendment Request | 996 | 1 | 4 | 0 |
| ✅ | `pain.010.001.05` | Mandate Amendment Request | 1,069 | 1 | 4 | 0 |
| ✅ | `pain.010.001.06` | Mandate Amendment Request | 1,517 | 1 | 4 | 0 |
| ✅ | `pain.010.001.07` | Mandate Amendment Request | 1,517 | 5 | 8 | 0 |
| ✅ | `pain.010.001.08` **latest** | Mandate Amendment Request | 1,619 | 5 | 10 | 0 |
| ✅ | `pain.011.001.01` | Mandate Cancellation Request | 583 | 0 | 0 | 0 |
| ✅ | `pain.011.001.02` | Mandate Cancellation Request | 588 | 0 | 1 | 0 |
| ✅ | `pain.011.001.03` | Mandate Cancellation Request | 592 | 1 | 2 | 0 |
| ✅ | `pain.011.001.04` | Mandate Cancellation Request | 603 | 1 | 2 | 0 |
| ✅ | `pain.011.001.05` | Mandate Cancellation Request | 639 | 1 | 2 | 0 |
| ✅ | `pain.011.001.06` | Mandate Cancellation Request | 912 | 1 | 2 | 0 |
| ✅ | `pain.011.001.07` | Mandate Cancellation Request | 912 | 3 | 4 | 0 |
| ✅ | `pain.011.001.08` **latest** | Mandate Cancellation Request | 974 | 3 | 6 | 0 |
| ✅ | `pain.012.001.01` | Mandate Acceptance Report | 539 | 0 | 0 | 0 |
| ✅ | `pain.012.001.02` | Mandate Acceptance Report | 544 | 0 | 1 | 0 |
| ✅ | `pain.012.001.03` | Mandate Acceptance Report | 548 | 1 | 2 | 0 |
| ✅ | `pain.012.001.04` | Mandate Acceptance Report | 559 | 1 | 2 | 0 |
| ✅ | `pain.012.001.05` | Mandate Acceptance Report | 594 | 2 | 2 | 0 |
| ✅ | `pain.012.001.06` | Mandate Acceptance Report | 846 | 2 | 2 | 0 |
| ✅ | `pain.012.001.07` | Mandate Acceptance Report | 846 | 4 | 4 | 0 |
| ✅ | `pain.012.001.08` **latest** | Mandate Acceptance Report | 903 | 4 | 6 | 0 |
| ✅ | `pain.013.001.01` | Creditor Payment Activation Request | 840 | 9 | 7 | 2 |
| ✅ | `pain.013.001.02` | Creditor Payment Activation Request | 861 | 9 | 8 | 2 |
| ✅ | `pain.013.001.03` | Creditor Payment Activation Request | 865 | 10 | 9 | 0 |
| ✅ | `pain.013.001.04` | Creditor Payment Activation Request | 1,019 | 10 | 9 | 0 |
| ✅ | `pain.013.001.05` | Creditor Payment Activation Request | 1,058 | 10 | 9 | 0 |
| ✅ | `pain.013.001.06` | Creditor Payment Activation Request | 1,062 | 10 | 9 | 0 |
| ✅ | `pain.013.001.07` | Creditor Payment Activation Request | 1,597 | 10 | 9 | 0 |
| ✅ | `pain.013.001.08` | Creditor Payment Activation Request | 1,649 | 10 | 9 | 0 |
| ✅ | `pain.013.001.09` | Creditor Payment Activation Request | 1,649 | 12 | 11 | 0 |
| ✅ | `pain.013.001.10` | Creditor Payment Activation Request | 1,776 | 15 | 13 | 0 |
| ✅ | `pain.013.001.11` | Creditor Payment Activation Request | 1,842 | 15 | 15 | 0 |
| ✅ | `pain.013.001.12` **latest** | Creditor Payment Activation Request | 1,852 | 16 | 15 | 0 |
| ✅ | `pain.014.001.01` | Creditor Payment Activation Request Status Report | 1,300 | 22 | 1 | 0 |
| ✅ | `pain.014.001.02` | Creditor Payment Activation Request Status Report | 1,310 | 22 | 2 | 0 |
| ✅ | `pain.014.001.03` | Creditor Payment Activation Request Status Report | 841 | 13 | 3 | 0 |
| ✅ | `pain.014.001.04` | Creditor Payment Activation Request Status Report | 841 | 13 | 3 | 0 |
| ✅ | `pain.014.001.05` | Creditor Payment Activation Request Status Report | 1,045 | 13 | 3 | 0 |
| ✅ | `pain.014.001.06` | Creditor Payment Activation Request Status Report | 1,049 | 13 | 3 | 0 |
| ✅ | `pain.014.001.07` | Creditor Payment Activation Request Status Report | 1,678 | 13 | 3 | 0 |
| ✅ | `pain.014.001.08` | Creditor Payment Activation Request Status Report | 1,720 | 13 | 3 | 0 |
| ✅ | `pain.014.001.09` | Creditor Payment Activation Request Status Report | 1,720 | 15 | 5 | 0 |
| ✅ | `pain.014.001.10` | Creditor Payment Activation Request Status Report | 1,848 | 17 | 7 | 0 |
| ✅ | `pain.014.001.11` | Creditor Payment Activation Request Status Report | 1,919 | 17 | 9 | 0 |
| ✅ | `pain.014.001.12` **latest** | Creditor Payment Activation Request Status Report | 1,923 | 17 | 9 | 0 |
| ✅ | `pain.017.001.01` | Mandate Copy Request | 591 | 1 | 2 | 0 |
| ✅ | `pain.017.001.02` | Mandate Copy Request | 843 | 1 | 2 | 0 |
| ✅ | `pain.017.001.03` | Mandate Copy Request | 843 | 3 | 4 | 0 |
| ✅ | `pain.017.001.04` **latest** | Mandate Copy Request | 900 | 3 | 6 | 0 |
| ✅ | `pain.018.001.01` | Mandate Suspension Request | 641 | 1 | 2 | 0 |
| ✅ | `pain.018.001.02` | Mandate Suspension Request | 914 | 1 | 2 | 0 |
| ✅ | `pain.018.001.03` | Mandate Suspension Request | 914 | 3 | 4 | 0 |
| ✅ | `pain.018.001.04` **latest** | Mandate Suspension Request | 976 | 3 | 6 | 0 |

[All areas](../MessageCoverage.md)
