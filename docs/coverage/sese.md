# sese: Securities Settlement

472 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `sese.001.001.01` | Transfer Out Instruction | 618 | 5 | 4 | 0 |
| ✅ | `sese.001.001.02` | Transfer Out Instruction | 673 | 6 | 5 | 0 |
| ✅ | `sese.001.001.03` | Transfer Out Instruction | 713 | 6 | 5 | 0 |
| ✅ | `sese.001.001.04` | Transfer Out Instruction | 798 | 7 | 5 | 0 |
| ✅ | `sese.001.001.05` | Transfer Out Instruction | 911 | 7 | 5 | 0 |
| ✅ | `sese.001.001.06` | Transfer Out Instruction | 920 | 7 | 5 | 0 |
| ✅ | `sese.001.001.07` | Transfer Out Instruction | 1,139 | 10 | 5 | 0 |
| ✅ | `sese.001.001.08` | Transfer Out Instruction | 1,296 | 14 | 6 | 0 |
| ✅ | `sese.001.001.09` | Transfer Out Instruction | 1,586 | 16 | 23 | 0 |
| ✅ | `sese.001.001.10` **latest** | Transfer Out Instruction | 1,663 | 20 | 24 | 0 |
| ✅ | `sese.002.001.01` | Transfer Out Cancellation Instruction | 619 | 5 | 4 | 0 |
| ✅ | `sese.002.001.02` | Transfer Out Cancellation Request | 679 | 6 | 5 | 0 |
| ✅ | `sese.002.001.03` | Transfer Out Cancellation Request | 704 | 6 | 5 | 0 |
| ✅ | `sese.002.001.04` | Transfer Out Cancellation Request | 789 | 6 | 5 | 0 |
| ✅ | `sese.002.001.05` | Transfer Out Cancellation Request | 948 | 6 | 5 | 0 |
| ✅ | `sese.002.001.06` | Transfer Out Cancellation Request | 957 | 6 | 5 | 0 |
| ✅ | `sese.002.001.07` | Transfer Out Cancellation Request | 1,193 | 9 | 5 | 0 |
| ✅ | `sese.002.001.08` | Transfer Out Cancellation Request | 138 | 0 | 0 | 0 |
| ✅ | `sese.002.001.09` **latest** | Transfer Out Cancellation Request | 138 | 0 | 0 | 0 |
| ✅ | `sese.003.001.01` | Transfer Out Confirmation | 702 | 5 | 4 | 0 |
| ✅ | `sese.003.001.02` | Transfer Out Confirmation | 684 | 7 | 5 | 0 |
| ✅ | `sese.003.001.03` | Transfer Out Confirmation | 722 | 7 | 5 | 0 |
| ✅ | `sese.003.001.04` | Transfer Out Confirmation | 813 | 9 | 5 | 0 |
| ✅ | `sese.003.001.05` | Transfer Out Confirmation | 929 | 9 | 5 | 0 |
| ✅ | `sese.003.001.06` | Transfer Out Confirmation | 938 | 9 | 5 | 0 |
| ✅ | `sese.003.001.07` | Transfer Out Confirmation | 1,158 | 11 | 6 | 0 |
| ✅ | `sese.003.001.08` | Transfer Out Confirmation | 1,313 | 14 | 7 | 0 |
| ✅ | `sese.003.001.09` | Transfer Out Confirmation | 1,604 | 17 | 23 | 0 |
| ✅ | `sese.003.001.10` **latest** | Transfer Out Confirmation | 1,681 | 21 | 24 | 0 |
| ✅ | `sese.004.001.01` | Reversal Of Transfer Out Confirmation | 702 | 5 | 4 | 0 |
| ✅ | `sese.004.001.02` | Reversal Of Transfer Out Confirmation | 689 | 8 | 5 | 0 |
| ✅ | `sese.004.001.03` | Reversal Of Transfer Out Confirmation | 712 | 8 | 5 | 0 |
| ✅ | `sese.004.001.04` | Reversal Of Transfer Out Confirmation | 801 | 7 | 5 | 0 |
| ✅ | `sese.004.001.05` | Reversal Of Transfer Out Confirmation | 962 | 7 | 5 | 0 |
| ✅ | `sese.004.001.06` | Reversal Of Transfer Out Confirmation | 971 | 7 | 5 | 0 |
| ✅ | `sese.004.001.07` | Reversal Of Transfer Out Confirmation | 1,208 | 9 | 6 | 0 |
| ✅ | `sese.004.001.08` | Reversal Of Transfer Out Confirmation | 138 | 0 | 0 | 0 |
| ✅ | `sese.004.001.09` **latest** | Reversal Of Transfer Out Confirmation | 139 | 0 | 0 | 0 |
| ✅ | `sese.005.001.01` | Transfer In Instruction | 595 | 5 | 3 | 0 |
| ✅ | `sese.005.001.02` | Transfer In Instruction | 647 | 6 | 4 | 0 |
| ✅ | `sese.005.001.03` | Transfer In Instruction | 685 | 6 | 4 | 0 |
| ✅ | `sese.005.001.04` | Transfer In Instruction | 770 | 7 | 4 | 0 |
| ✅ | `sese.005.001.05` | Transfer In Instruction | 875 | 7 | 4 | 0 |
| ✅ | `sese.005.001.06` | Transfer In Instruction | 884 | 7 | 4 | 0 |
| ✅ | `sese.005.001.07` | Transfer In Instruction | 1,098 | 9 | 5 | 0 |
| ✅ | `sese.005.001.08` | Transfer In Instruction | 1,296 | 13 | 7 | 0 |
| ✅ | `sese.005.001.09` | Transfer In Instruction | 1,587 | 16 | 23 | 0 |
| ✅ | `sese.005.001.10` **latest** | Transfer In Instruction | 1,664 | 20 | 24 | 0 |
| ✅ | `sese.006.001.01` | Transfer In Cancellation Instruction | 596 | 5 | 3 | 0 |
| ✅ | `sese.006.001.02` | Transfer In Cancellation Request | 653 | 6 | 4 | 0 |
| ✅ | `sese.006.001.03` | Transfer In Cancellation Request | 678 | 6 | 4 | 0 |
| ✅ | `sese.006.001.04` | Transfer In Cancellation Request | 763 | 6 | 4 | 0 |
| ✅ | `sese.006.001.05` | Transfer In Cancellation Request | 919 | 6 | 4 | 0 |
| ✅ | `sese.006.001.06` | Transfer In Cancellation Request | 928 | 6 | 4 | 0 |
| ✅ | `sese.006.001.07` | Transfer In Cancellation Request | 1,159 | 8 | 5 | 0 |
| ✅ | `sese.006.001.08` | Transfer In Cancellation Request | 138 | 0 | 0 | 0 |
| ✅ | `sese.006.001.09` **latest** | Transfer In Cancellation Request | 139 | 0 | 0 | 0 |
| ✅ | `sese.007.001.01` | Transfer In Confirmation | 701 | 5 | 4 | 0 |
| ✅ | `sese.007.001.02` | Transfer In Confirmation | 681 | 6 | 5 | 0 |
| ✅ | `sese.007.001.03` | Transfer In Confirmation | 719 | 6 | 5 | 0 |
| ✅ | `sese.007.001.04` | Transfer In Confirmation | 810 | 8 | 5 | 0 |
| ✅ | `sese.007.001.05` | Transfer In Confirmation | 926 | 8 | 5 | 0 |
| ✅ | `sese.007.001.06` | Transfer In Confirmation | 935 | 8 | 5 | 0 |
| ✅ | `sese.007.001.07` | Transfer In Confirmation | 1,156 | 11 | 6 | 0 |
| ✅ | `sese.007.001.08` | Transfer In Confirmation | 1,314 | 14 | 7 | 0 |
| ✅ | `sese.007.001.09` | Transfer In Confirmation | 1,605 | 17 | 23 | 0 |
| ✅ | `sese.007.001.10` **latest** | Transfer In Confirmation | 1,682 | 21 | 24 | 0 |
| ✅ | `sese.008.001.01` | Reversal Of Transfer In Confirmation | 701 | 5 | 4 | 0 |
| ✅ | `sese.008.001.02` | Reversal Of Transfer In Confirmation | 686 | 7 | 5 | 0 |
| ✅ | `sese.008.001.03` | Reversal Of Transfer In Confirmation | 709 | 7 | 5 | 0 |
| ✅ | `sese.008.001.04` | Reversal Of Transfer In Confirmation | 798 | 6 | 5 | 0 |
| ✅ | `sese.008.001.05` | Reversal Of Transfer In Confirmation | 959 | 6 | 5 | 0 |
| ✅ | `sese.008.001.06` | Reversal Of Transfer In Confirmation | 968 | 6 | 5 | 0 |
| ✅ | `sese.008.001.07` | Reversal Of Transfer In Confirmation | 1,205 | 8 | 7 | 0 |
| ✅ | `sese.008.001.08` | Reversal Of Transfer In Confirmation | 140 | 0 | 0 | 0 |
| ✅ | `sese.008.001.09` **latest** | Reversal Of Transfer In Confirmation | 140 | 0 | 0 | 0 |
| ✅ | `sese.009.001.01` | Request For Transfer Status Report | 215 | 0 | 2 | 0 |
| ✅ | `sese.009.001.02` | Request For Transfer Status Report | 171 | 0 | 3 | 0 |
| ✅ | `sese.009.001.03` | Request For Transfer Status Report | 171 | 0 | 3 | 0 |
| ✅ | `sese.009.001.04` | Request For Transfer Status Report | 189 | 1 | 2 | 0 |
| ✅ | `sese.009.001.05` | Request For Transfer Status Report | 205 | 2 | 3 | 0 |
| ✅ | `sese.009.001.06` | Request For Transfer Status Report | 217 | 2 | 3 | 0 |
| ✅ | `sese.009.001.07` | Request For Transfer Status Report | 225 | 2 | 3 | 0 |
| ✅ | `sese.009.001.08` | Request For Transfer Status Report | 552 | 1 | 2 | 0 |
| ✅ | `sese.009.001.09` **latest** | Request For Transfer Status Report | 590 | 1 | 4 | 0 |
| ✅ | `sese.010.001.01` | Transfer Cancellation Status Report | 114 | 1 | 0 | 0 |
| ✅ | `sese.010.001.02` | Transfer Cancellation Status Report | 107 | 0 | 3 | 0 |
| ✅ | `sese.010.001.03` | Transfer Cancellation Status Report | 137 | 0 | 3 | 0 |
| ✅ | `sese.010.001.04` | Transfer Cancellation Status Report | 141 | 1 | 2 | 0 |
| ✅ | `sese.010.001.05` | Transfer Cancellation Status Report | 157 | 1 | 2 | 0 |
| ✅ | `sese.010.001.06` | Transfer Cancellation Status Report | 163 | 1 | 2 | 0 |
| ✅ | `sese.010.001.07` **latest** | Transfer Cancellation Status Report | 163 | 1 | 2 | 0 |
| ✅ | `sese.011.001.01` | Transfer Instruction Status Report | 138 | 1 | 0 | 0 |
| ✅ | `sese.011.001.02` | Transfer Instruction Status Report | 172 | 0 | 3 | 0 |
| ✅ | `sese.011.001.03` | Transfer Instruction Status Report | 202 | 0 | 3 | 0 |
| ✅ | `sese.011.001.04` | Transfer Instruction Status Report | 200 | 1 | 2 | 0 |
| ✅ | `sese.011.001.05` | Transfer Instruction Status Report | 224 | 1 | 2 | 0 |
| ✅ | `sese.011.001.06` | Transfer Instruction Status Report | 392 | 4 | 3 | 0 |
| ✅ | `sese.011.001.07` | Transfer Instruction Status Report | 1,113 | 5 | 3 | 0 |
| ✅ | `sese.011.001.08` | Transfer Instruction Status Report | 1,115 | 5 | 3 | 0 |
| ✅ | `sese.011.001.09` | Transfer Instruction Status Report | 1,614 | 6 | 6 | 0 |
| ✅ | `sese.011.001.10` **latest** | Transfer Instruction Status Report | 1,755 | 10 | 9 | 0 |
| ✅ | `sese.012.001.02` | PEP Or ISA Or Portfolio Transfer Instruction | 425 | 6 | 8 | 0 |
| ✅ | `sese.012.001.03` | Portfolio Transfer Instruction | 460 | 4 | 9 | 0 |
| ✅ | `sese.012.001.04` | Portfolio Transfer Instruction | 544 | 4 | 9 | 0 |
| ✅ | `sese.012.001.05` | Portfolio Transfer Instruction | 556 | 6 | 7 | 0 |
| ✅ | `sese.012.001.06` | Portfolio Transfer Instruction | 557 | 6 | 7 | 0 |
| ✅ | `sese.012.001.07` | Portfolio Transfer Instruction | 778 | 8 | 7 | 0 |
| ✅ | `sese.012.001.08` | Portfolio Transfer Instruction | 818 | 8 | 7 | 0 |
| ✅ | `sese.012.001.09` | Portfolio Transfer Instruction | 2,873 | 18 | 28 | 0 |
| ✅ | `sese.012.001.10` | Portfolio Transfer Instruction | 2,994 | 20 | 28 | 0 |
| ✅ | `sese.012.001.11` | Portfolio Transfer Instruction | 2,997 | 20 | 28 | 0 |
| ✅ | `sese.012.001.12` **latest** | Portfolio Transfer Instruction | 3,177 | 24 | 31 | 0 |
| ✅ | `sese.013.001.02` | PEP Or ISA Or Portfolio Transfer Confirmation | 430 | 6 | 8 | 0 |
| ✅ | `sese.013.001.03` | Portfolio Transfer Confirmation | 458 | 4 | 8 | 0 |
| ✅ | `sese.013.001.04` | Portfolio Transfer Confirmation | 550 | 4 | 8 | 0 |
| ✅ | `sese.013.001.05` | Portfolio Transfer Confirmation | 560 | 6 | 6 | 0 |
| ✅ | `sese.013.001.06` | Portfolio Transfer Confirmation | 561 | 6 | 6 | 0 |
| ✅ | `sese.013.001.07` | Portfolio Transfer Confirmation | 782 | 8 | 6 | 0 |
| ✅ | `sese.013.001.08` | Portfolio Transfer Confirmation | 820 | 8 | 6 | 0 |
| ✅ | `sese.013.001.09` | Portfolio Transfer Confirmation | 3,029 | 18 | 30 | 0 |
| ✅ | `sese.013.001.10` | Portfolio Transfer Confirmation | 3,175 | 19 | 29 | 0 |
| ✅ | `sese.013.001.11` | Portfolio Transfer Confirmation | 3,180 | 19 | 29 | 0 |
| ✅ | `sese.013.001.12` **latest** | Portfolio Transfer Confirmation | 3,360 | 23 | 32 | 0 |
| ✅ | `sese.014.001.02` | PEP Or ISA Or Portfolio Transfer Cancellation Request | 431 | 6 | 8 | 0 |
| ✅ | `sese.014.001.03` | Portfolio Transfer Cancellation Request | 450 | 4 | 9 | 0 |
| ✅ | `sese.014.001.04` | Portfolio Transfer Cancellation Request | 531 | 1 | 6 | 0 |
| ✅ | `sese.014.001.05` | Portfolio Transfer Cancellation Request | 560 | 1 | 6 | 0 |
| ✅ | `sese.014.001.06` | Portfolio Transfer Cancellation Request | 561 | 1 | 6 | 0 |
| ✅ | `sese.014.001.07` | Portfolio Transfer Cancellation Request | 782 | 3 | 6 | 0 |
| ✅ | `sese.014.001.08` | Portfolio Transfer Cancellation Request | 136 | 0 | 0 | 0 |
| ✅ | `sese.014.001.09` **latest** | Portfolio Transfer Cancellation Request | 136 | 0 | 0 | 0 |
| ✅ | `sese.018.001.01` | PEP Or ISA Or Portfolio Information | 356 | 6 | 8 | 0 |
| ✅ | `sese.018.001.02` | Account Holding Information | 385 | 4 | 9 | 0 |
| ✅ | `sese.018.001.03` | Account Holding Information | 427 | 4 | 9 | 0 |
| ✅ | `sese.018.001.04` | Account Holding Information | 439 | 6 | 7 | 0 |
| ✅ | `sese.018.001.05` | Account Holding Information | 434 | 6 | 7 | 0 |
| ✅ | `sese.018.001.06` | Account Holding Information | 458 | 6 | 7 | 0 |
| ✅ | `sese.018.001.07` | Account Holding Information | 1,949 | 15 | 27 | 0 |
| ✅ | `sese.018.001.08` | Account Holding Information | 2,200 | 17 | 27 | 0 |
| ✅ | `sese.018.001.09` | Account Holding Information | 2,208 | 17 | 27 | 0 |
| ✅ | `sese.018.001.10` **latest** | Account Holding Information | 2,292 | 21 | 29 | 0 |
| ✅ | `sese.019.001.01` | Request For PEP Or ISA Or Portfolio Information | 341 | 5 | 7 | 0 |
| ✅ | `sese.019.001.02` | Account Holding Information Request | 360 | 3 | 8 | 0 |
| ✅ | `sese.019.001.03` | Account Holding Information Request | 370 | 4 | 7 | 0 |
| ✅ | `sese.019.001.04` | Account Holding Information Request | 368 | 5 | 6 | 0 |
| ✅ | `sese.019.001.05` | Account Holding Information Request | 388 | 5 | 6 | 0 |
| ✅ | `sese.019.001.06` | Account Holding Information Request | 1,299 | 7 | 13 | 0 |
| ✅ | `sese.019.001.07` | Account Holding Information Request | 1,361 | 9 | 13 | 0 |
| ✅ | `sese.019.001.08` | Account Holding Information Request | 1,364 | 9 | 13 | 0 |
| ✅ | `sese.019.001.09` **latest** | Account Holding Information Request | 1,390 | 9 | 14 | 0 |
| ✅ | `sese.020.001.01` | Securities Transaction Cancellation Request | 563 | 26 | 11 | 0 |
| ✅ | `sese.020.001.02` | Securities Transaction Cancellation Request | 514 | 29 | 13 | 0 |
| ✅ | `sese.020.001.03` | Securities Transaction Cancellation Request | 514 | 29 | 13 | 0 |
| ✅ | `sese.020.001.04` | Securities Transaction Cancellation Request | 515 | 30 | 14 | 0 |
| ✅ | `sese.020.001.05` | Securities Transaction Cancellation Request | 524 | 13 | 3 | 0 |
| ✅ | `sese.020.001.06` | Securities Transaction Cancellation Request | 524 | 13 | 3 | 0 |
| ✅ | `sese.020.001.07` | Securities Transaction Cancellation Request | 636 | 36 | 3 | 0 |
| ✅ | `sese.020.001.08` | Securities Transaction Cancellation Request | 643 | 36 | 3 | 0 |
| ✅ | `sese.020.001.09` **latest** | Securities Transaction Cancellation Request | 668 | 40 | 4 | 0 |
| ✅ | `sese.020.002.05` | Securities Transaction Cancellation Request002 | 451 | 13 | 3 | 0 |
| ✅ | `sese.020.002.06` | Securities Transaction Cancellation Request002 | 451 | 13 | 3 | 0 |
| ✅ | `sese.020.002.07` **latest** | Securities Transaction Cancellation Request002 | 585 | 36 | 3 | 0 |
| ✅ | `sese.021.001.01` | Securities Transaction Status Query | 99 | 3 | 2 | 0 |
| ✅ | `sese.021.001.02` | Securities Transaction Status Query | 50 | 3 | 3 | 0 |
| ✅ | `sese.021.001.03` | Securities Transaction Status Query | 50 | 3 | 3 | 0 |
| ✅ | `sese.021.001.04` | Securities Transaction Status Query | 49 | 0 | 2 | 0 |
| ✅ | `sese.021.001.05` | Securities Transaction Status Query | 49 | 0 | 2 | 0 |
| ✅ | `sese.021.001.06` | Securities Transaction Status Query | 60 | 3 | 2 | 0 |
| ✅ | `sese.021.001.07` | Securities Transaction Status Query | 61 | 3 | 2 | 0 |
| ✅ | `sese.021.001.08` **latest** | Securities Transaction Status Query | 61 | 3 | 2 | 0 |
| ✅ | `sese.021.002.04` | Securities Transaction Status Query002 | 65 | 0 | 2 | 0 |
| ✅ | `sese.021.002.05` | Securities Transaction Status Query002 | 65 | 0 | 2 | 0 |
| ✅ | `sese.021.002.06` **latest** | Securities Transaction Status Query002 | 79 | 3 | 2 | 0 |
| ✅ | `sese.022.001.01` | Securities Status Or Statement Query Status Advice | 155 | 5 | 3 | 0 |
| ✅ | `sese.022.001.02` | Securities Status Or Statement Query Status Advice | 106 | 5 | 4 | 0 |
| ✅ | `sese.022.001.03` | Securities Status Or Statement Query Status Advice | 117 | 5 | 4 | 0 |
| ✅ | `sese.022.001.04` | Securities Status Or Statement Query Status Advice | 115 | 1 | 1 | 0 |
| ✅ | `sese.022.001.05` | Securities Status Or Statement Query Status Advice | 115 | 1 | 1 | 0 |
| ✅ | `sese.022.001.06` | Securities Status Or Statement Query Status Advice | 125 | 3 | 1 | 0 |
| ✅ | `sese.022.001.07` | Securities Status Or Statement Query Status Advice | 129 | 3 | 2 | 0 |
| ✅ | `sese.022.001.08` **latest** | Securities Status Or Statement Query Status Advice | 129 | 3 | 2 | 0 |
| ✅ | `sese.022.002.04` | Securities Status Or Statement Query Status Advice002 | 137 | 1 | 1 | 0 |
| ✅ | `sese.022.002.05` | Securities Status Or Statement Query Status Advice002 | 137 | 1 | 1 | 0 |
| ✅ | `sese.022.002.06` **latest** | Securities Status Or Statement Query Status Advice002 | 149 | 3 | 1 | 0 |
| ✅ | `sese.023.001.01` | Securities Settlement Transaction Instruction | 3,094 | 165 | 94 | 0 |
| ✅ | `sese.023.001.02` | Securities Settlement Transaction Instruction | 3,139 | 176 | 100 | 0 |
| ✅ | `sese.023.001.03` | Securities Settlement Transaction Instruction | 3,088 | 174 | 98 | 0 |
| ✅ | `sese.023.001.04` | Securities Settlement Transaction Instruction | 3,150 | 176 | 98 | 0 |
| ✅ | `sese.023.001.05` | Securities Settlement Transaction Instruction | 3,152 | 177 | 97 | 0 |
| ✅ | `sese.023.001.06` | Securities Settlement Transaction Instruction | 3,068 | 49 | 67 | 0 |
| ✅ | `sese.023.001.07` | Securities Settlement Transaction Instruction | 3,068 | 49 | 67 | 0 |
| ✅ | `sese.023.001.08` | Securities Settlement Transaction Instruction | 3,088 | 49 | 67 | 0 |
| ✅ | `sese.023.001.09` | Securities Settlement Transaction Instruction | 3,089 | 49 | 67 | 0 |
| ✅ | `sese.023.001.10` | Securities Settlement Transaction Instruction | 3,089 | 49 | 67 | 0 |
| ✅ | `sese.023.001.11` | Securities Settlement Transaction Instruction | 3,339 | 100 | 67 | 0 |
| ✅ | `sese.023.001.12` | Securities Settlement Transaction Instruction | 3,446 | 104 | 68 | 0 |
| ✅ | `sese.023.001.13` **latest** | Securities Settlement Transaction Instruction | 3,460 | 104 | 69 | 0 |
| ✅ | `sese.023.002.06` | Securities Settlement Transaction Instruction002 | 3,020 | 49 | 67 | 0 |
| ✅ | `sese.023.002.07` | Securities Settlement Transaction Instruction002 | 3,020 | 49 | 67 | 0 |
| ✅ | `sese.023.002.08` | Securities Settlement Transaction Instruction002 | 3,040 | 49 | 67 | 0 |
| ✅ | `sese.023.002.09` | Securities Settlement Transaction Instruction002 | 3,041 | 49 | 67 | 0 |
| ✅ | `sese.023.002.10` | Securities Settlement Transaction Instruction002 | 3,041 | 49 | 67 | 0 |
| ✅ | `sese.023.002.11` **latest** | Securities Settlement Transaction Instruction002 | 3,341 | 100 | 67 | 0 |
| ✅ | `sese.024.001.01` | Securities Settlement Transaction Status Advice | 963 | 36 | 30 | 0 |
| ✅ | `sese.024.001.02` | Securities Settlement Transaction Status Advice | 928 | 40 | 32 | 0 |
| ✅ | `sese.024.001.03` | Securities Settlement Transaction Status Advice | 944 | 40 | 36 | 0 |
| ✅ | `sese.024.001.04` | Securities Settlement Transaction Status Advice | 946 | 40 | 36 | 0 |
| ✅ | `sese.024.001.05` | Securities Settlement Transaction Status Advice | 947 | 41 | 35 | 0 |
| ✅ | `sese.024.001.06` | Securities Settlement Transaction Status Advice | 947 | 41 | 35 | 0 |
| ✅ | `sese.024.001.07` | Securities Settlement Transaction Status Advice | 960 | 23 | 9 | 0 |
| ✅ | `sese.024.001.08` | Securities Settlement Transaction Status Advice | 962 | 23 | 9 | 0 |
| ✅ | `sese.024.001.09` | Securities Settlement Transaction Status Advice | 962 | 23 | 9 | 0 |
| ✅ | `sese.024.001.10` | Securities Settlement Transaction Status Advice | 962 | 23 | 9 | 0 |
| ✅ | `sese.024.001.11` | Securities Settlement Transaction Status Advice | 962 | 23 | 9 | 0 |
| ✅ | `sese.024.001.12` | Securities Settlement Transaction Status Advice | 1,090 | 46 | 9 | 0 |
| ✅ | `sese.024.001.13` | Securities Settlement Transaction Status Advice | 1,104 | 46 | 9 | 0 |
| ✅ | `sese.024.001.14` **latest** | Securities Settlement Transaction Status Advice | 1,140 | 52 | 10 | 0 |
| ✅ | `sese.024.002.07` | Securities Settlement Transaction Status Advice002 | 909 | 23 | 9 | 0 |
| ✅ | `sese.024.002.08` | Securities Settlement Transaction Status Advice002 | 911 | 23 | 9 | 0 |
| ✅ | `sese.024.002.09` | Securities Settlement Transaction Status Advice002 | 911 | 23 | 9 | 0 |
| ✅ | `sese.024.002.10` | Securities Settlement Transaction Status Advice002 | 911 | 23 | 9 | 0 |
| ✅ | `sese.024.002.11` | Securities Settlement Transaction Status Advice002 | 911 | 23 | 9 | 0 |
| ✅ | `sese.024.002.12` **latest** | Securities Settlement Transaction Status Advice002 | 1,062 | 46 | 9 | 0 |
| ✅ | `sese.025.001.01` | Securities Settlement Transaction Confirmation | 3,037 | 163 | 90 | 0 |
| ✅ | `sese.025.001.02` | Securities Settlement Transaction Confirmation | 3,082 | 177 | 97 | 0 |
| ✅ | `sese.025.001.03` | Securities Settlement Transaction Confirmation | 3,031 | 175 | 95 | 0 |
| ✅ | `sese.025.001.04` | Securities Settlement Transaction Confirmation | 3,091 | 177 | 95 | 0 |
| ✅ | `sese.025.001.05` | Securities Settlement Transaction Confirmation | 3,093 | 178 | 94 | 0 |
| ✅ | `sese.025.001.06` | Securities Settlement Transaction Confirmation | 3,012 | 43 | 63 | 0 |
| ✅ | `sese.025.001.07` | Securities Settlement Transaction Confirmation | 3,012 | 43 | 63 | 0 |
| ✅ | `sese.025.001.08` | Securities Settlement Transaction Confirmation | 3,027 | 43 | 63 | 0 |
| ✅ | `sese.025.001.09` | Securities Settlement Transaction Confirmation | 3,028 | 43 | 63 | 0 |
| ✅ | `sese.025.001.10` | Securities Settlement Transaction Confirmation | 3,028 | 43 | 63 | 0 |
| ✅ | `sese.025.001.11` | Securities Settlement Transaction Confirmation | 3,279 | 94 | 63 | 0 |
| ✅ | `sese.025.001.12` | Securities Settlement Transaction Confirmation | 3,386 | 98 | 64 | 0 |
| ✅ | `sese.025.001.13` **latest** | Securities Settlement Transaction Confirmation | 3,400 | 98 | 64 | 0 |
| ✅ | `sese.025.002.06` | Securities Settlement Transaction Confirmation002 | 2,960 | 43 | 63 | 0 |
| ✅ | `sese.025.002.07` | Securities Settlement Transaction Confirmation002 | 2,960 | 43 | 63 | 0 |
| ✅ | `sese.025.002.08` | Securities Settlement Transaction Confirmation002 | 2,975 | 43 | 63 | 0 |
| ✅ | `sese.025.002.09` | Securities Settlement Transaction Confirmation002 | 2,976 | 43 | 63 | 0 |
| ✅ | `sese.025.002.10` | Securities Settlement Transaction Confirmation002 | 2,976 | 43 | 63 | 0 |
| ✅ | `sese.025.002.11` **latest** | Securities Settlement Transaction Confirmation002 | 3,278 | 94 | 63 | 0 |
| ✅ | `sese.026.001.01` | Securities Settlement Transaction Reversal Advice | 3,040 | 164 | 86 | 0 |
| ✅ | `sese.026.001.02` | Securities Settlement Transaction Reversal Advice | 3,085 | 178 | 93 | 0 |
| ✅ | `sese.026.001.03` | Securities Settlement Transaction Reversal Advice | 3,034 | 176 | 91 | 0 |
| ✅ | `sese.026.001.04` | Securities Settlement Transaction Reversal Advice | 3,036 | 177 | 90 | 0 |
| ✅ | `sese.026.001.05` | Securities Settlement Transaction Reversal Advice | 2,944 | 42 | 59 | 0 |
| ✅ | `sese.026.001.06` | Securities Settlement Transaction Reversal Advice | 2,944 | 42 | 59 | 0 |
| ✅ | `sese.026.001.07` | Securities Settlement Transaction Reversal Advice | 2,959 | 42 | 59 | 0 |
| ✅ | `sese.026.001.08` | Securities Settlement Transaction Reversal Advice | 2,960 | 42 | 59 | 0 |
| ✅ | `sese.026.001.09` | Securities Settlement Transaction Reversal Advice | 2,960 | 42 | 59 | 0 |
| ✅ | `sese.026.001.10` | Securities Settlement Transaction Reversal Advice | 3,210 | 93 | 59 | 0 |
| ✅ | `sese.026.001.11` | Securities Settlement Transaction Reversal Advice | 3,308 | 97 | 60 | 0 |
| ✅ | `sese.026.001.12` **latest** | Securities Settlement Transaction Reversal Advice | 3,322 | 97 | 60 | 0 |
| ✅ | `sese.026.002.05` | Securities Settlement Transaction Reversal Advice002 | 2,890 | 42 | 59 | 0 |
| ✅ | `sese.026.002.06` | Securities Settlement Transaction Reversal Advice002 | 2,890 | 42 | 59 | 0 |
| ✅ | `sese.026.002.07` | Securities Settlement Transaction Reversal Advice002 | 2,905 | 42 | 59 | 0 |
| ✅ | `sese.026.002.08` | Securities Settlement Transaction Reversal Advice002 | 2,906 | 42 | 59 | 0 |
| ✅ | `sese.026.002.09` | Securities Settlement Transaction Reversal Advice002 | 2,906 | 42 | 59 | 0 |
| ✅ | `sese.026.002.10` **latest** | Securities Settlement Transaction Reversal Advice002 | 3,207 | 93 | 59 | 0 |
| ✅ | `sese.027.001.01` | Securities Transaction Cancellation Request Status Advice | 653 | 28 | 15 | 0 |
| ✅ | `sese.027.001.02` | Securities Transaction Cancellation Request Status Advice | 610 | 32 | 17 | 0 |
| ✅ | `sese.027.001.03` | Securities Transaction Cancellation Request Status Advice | 610 | 32 | 17 | 0 |
| ✅ | `sese.027.001.04` | Securities Transaction Cancellation Request Status Advice | 610 | 32 | 17 | 0 |
| ✅ | `sese.027.001.05` | Securities Transaction Cancellation Request Status Advice | 607 | 13 | 4 | 0 |
| ✅ | `sese.027.001.06` | Securities Transaction Cancellation Request Status Advice | 607 | 13 | 4 | 0 |
| ✅ | `sese.027.001.07` | Securities Transaction Cancellation Request Status Advice | 719 | 36 | 4 | 0 |
| ✅ | `sese.027.001.08` | Securities Transaction Cancellation Request Status Advice | 726 | 36 | 4 | 0 |
| ✅ | `sese.027.001.09` **latest** | Securities Transaction Cancellation Request Status Advice | 754 | 40 | 5 | 0 |
| ✅ | `sese.027.002.05` | Securities Transaction Cancellation Request Status Advice002 | 543 | 13 | 4 | 0 |
| ✅ | `sese.027.002.06` | Securities Transaction Cancellation Request Status Advice002 | 543 | 13 | 4 | 0 |
| ✅ | `sese.027.002.07` **latest** | Securities Transaction Cancellation Request Status Advice002 | 678 | 36 | 4 | 0 |
| ✅ | `sese.028.001.01` | Securities Settlement Transaction Allegement Notification | 2,176 | 120 | 47 | 0 |
| ✅ | `sese.028.001.02` | Securities Settlement Transaction Allegement Notification | 1,735 | 93 | 48 | 0 |
| ✅ | `sese.028.001.03` | Securities Settlement Transaction Allegement Notification | 1,703 | 93 | 46 | 0 |
| ✅ | `sese.028.001.04` | Securities Settlement Transaction Allegement Notification | 1,704 | 94 | 45 | 0 |
| ✅ | `sese.028.001.05` | Securities Settlement Transaction Allegement Notification | 1,670 | 29 | 31 | 0 |
| ✅ | `sese.028.001.06` | Securities Settlement Transaction Allegement Notification | 1,670 | 29 | 31 | 0 |
| ✅ | `sese.028.001.07` | Securities Settlement Transaction Allegement Notification | 1,670 | 29 | 31 | 0 |
| ✅ | `sese.028.001.08` | Securities Settlement Transaction Allegement Notification | 1,670 | 29 | 31 | 0 |
| ✅ | `sese.028.001.09` | Securities Settlement Transaction Allegement Notification | 1,670 | 29 | 31 | 0 |
| ✅ | `sese.028.001.10` | Securities Settlement Transaction Allegement Notification | 1,788 | 52 | 31 | 0 |
| ✅ | `sese.028.001.11` | Securities Settlement Transaction Allegement Notification | 1,846 | 52 | 31 | 0 |
| ✅ | `sese.028.001.12` **latest** | Securities Settlement Transaction Allegement Notification | 1,878 | 56 | 32 | 0 |
| ✅ | `sese.028.002.05` | Securities Settlement Transaction Allegement Notification002 | 1,625 | 29 | 31 | 0 |
| ✅ | `sese.028.002.06` | Securities Settlement Transaction Allegement Notification002 | 1,625 | 29 | 31 | 0 |
| ✅ | `sese.028.002.07` | Securities Settlement Transaction Allegement Notification002 | 1,625 | 29 | 31 | 0 |
| ✅ | `sese.028.002.08` | Securities Settlement Transaction Allegement Notification002 | 1,625 | 29 | 31 | 0 |
| ✅ | `sese.028.002.09` | Securities Settlement Transaction Allegement Notification002 | 1,625 | 29 | 31 | 0 |
| ✅ | `sese.028.002.10` **latest** | Securities Settlement Transaction Allegement Notification002 | 1,765 | 52 | 31 | 0 |
| ✅ | `sese.029.001.01` | Securities Settlement Allegement Removal Advice | 536 | 28 | 11 | 0 |
| ✅ | `sese.029.001.02` | Securities Settlement Allegement Removal Advice | 486 | 31 | 13 | 0 |
| ✅ | `sese.029.001.03` | Securities Settlement Allegement Removal Advice | 486 | 31 | 13 | 0 |
| ✅ | `sese.029.001.04` | Securities Settlement Allegement Removal Advice | 483 | 12 | 2 | 0 |
| ✅ | `sese.029.001.05` | Securities Settlement Allegement Removal Advice | 483 | 12 | 2 | 0 |
| ✅ | `sese.029.001.06` | Securities Settlement Allegement Removal Advice | 595 | 35 | 2 | 0 |
| ✅ | `sese.029.001.07` | Securities Settlement Allegement Removal Advice | 601 | 35 | 2 | 0 |
| ✅ | `sese.029.001.08` **latest** | Securities Settlement Allegement Removal Advice | 626 | 39 | 3 | 0 |
| ✅ | `sese.029.002.04` | Securities Settlement Allegement Removal Advice002 | 405 | 12 | 2 | 0 |
| ✅ | `sese.029.002.05` | Securities Settlement Allegement Removal Advice002 | 405 | 12 | 2 | 0 |
| ✅ | `sese.029.002.06` **latest** | Securities Settlement Allegement Removal Advice002 | 540 | 35 | 2 | 0 |
| ✅ | `sese.030.001.01` | Securities Settlement Conditions Modification Request | 312 | 15 | 9 | 0 |
| ✅ | `sese.030.001.02` | Securities Settlement Conditions Modification Request | 290 | 19 | 11 | 0 |
| ✅ | `sese.030.001.03` | Securities Settlement Conditions Modification Request | 290 | 19 | 11 | 0 |
| ✅ | `sese.030.001.04` | Securities Settlement Conditions Modification Request | 290 | 19 | 11 | 0 |
| ✅ | `sese.030.001.05` | Securities Settlement Conditions Modification Request | 328 | 14 | 11 | 0 |
| ✅ | `sese.030.001.06` | Securities Settlement Conditions Modification Request | 328 | 7 | 6 | 0 |
| ✅ | `sese.030.001.07` | Securities Settlement Conditions Modification Request | 285 | 7 | 6 | 0 |
| ✅ | `sese.030.001.08` | Securities Settlement Conditions Modification Request | 290 | 7 | 6 | 0 |
| ✅ | `sese.030.001.09` | Securities Settlement Conditions Modification Request | 335 | 16 | 6 | 0 |
| ✅ | `sese.030.001.10` **latest** | Securities Settlement Conditions Modification Request | 338 | 16 | 6 | 0 |
| ✅ | `sese.030.002.06` | Securities Settlement Conditions Modification Request002 | 336 | 7 | 6 | 0 |
| ✅ | `sese.030.002.07` | Securities Settlement Conditions Modification Request002 | 290 | 7 | 6 | 0 |
| ✅ | `sese.030.002.08` | Securities Settlement Conditions Modification Request002 | 296 | 7 | 6 | 0 |
| ✅ | `sese.030.002.09` **latest** | Securities Settlement Conditions Modification Request002 | 351 | 16 | 6 | 0 |
| ✅ | `sese.031.001.01` | Securities Settlement Condition Modification Status Advice | 251 | 12 | 6 | 0 |
| ✅ | `sese.031.001.02` | Securities Settlement Condition Modification Status Advice | 227 | 12 | 7 | 0 |
| ✅ | `sese.031.001.03` | Securities Settlement Condition Modification Status Advice | 231 | 12 | 8 | 0 |
| ✅ | `sese.031.001.04` | Securities Settlement Condition Modification Status Advice | 231 | 12 | 8 | 0 |
| ✅ | `sese.031.001.05` | Securities Settlement Condition Modification Status Advice | 226 | 7 | 8 | 0 |
| ✅ | `sese.031.001.06` | Securities Settlement Condition Modification Status Advice | 226 | 7 | 8 | 0 |
| ✅ | `sese.031.001.07` | Securities Settlement Condition Modification Status Advice | 224 | 3 | 3 | 0 |
| ✅ | `sese.031.001.08` | Securities Settlement Condition Modification Status Advice | 228 | 3 | 3 | 0 |
| ✅ | `sese.031.001.09` | Securities Settlement Condition Modification Status Advice | 240 | 5 | 3 | 0 |
| ✅ | `sese.031.001.10` | Securities Settlement Condition Modification Status Advice | 243 | 5 | 3 | 0 |
| ✅ | `sese.031.001.11` **latest** | Securities Settlement Condition Modification Status Advice | 248 | 6 | 3 | 0 |
| ✅ | `sese.031.002.07` | Securities Settlement Condition Modification Status Advice002 | 251 | 3 | 3 | 0 |
| ✅ | `sese.031.002.08` | Securities Settlement Condition Modification Status Advice002 | 256 | 3 | 3 | 0 |
| ✅ | `sese.031.002.09` **latest** | Securities Settlement Condition Modification Status Advice002 | 272 | 5 | 3 | 0 |
| ✅ | `sese.032.001.01` | Securities Settlement Transaction Generation Notification | 2,518 | 129 | 66 | 0 |
| ✅ | `sese.032.001.02` | Securities Settlement Transaction Generation Notification | 2,564 | 141 | 72 | 0 |
| ✅ | `sese.032.001.03` | Securities Settlement Transaction Generation Notification | 2,525 | 139 | 73 | 0 |
| ✅ | `sese.032.001.04` | Securities Settlement Transaction Generation Notification | 2,583 | 141 | 73 | 0 |
| ✅ | `sese.032.001.05` | Securities Settlement Transaction Generation Notification | 2,585 | 142 | 72 | 0 |
| ✅ | `sese.032.001.06` | Securities Settlement Transaction Generation Notification | 2,511 | 40 | 43 | 0 |
| ✅ | `sese.032.001.07` | Securities Settlement Transaction Generation Notification | 2,514 | 41 | 42 | 0 |
| ✅ | `sese.032.001.08` | Securities Settlement Transaction Generation Notification | 2,529 | 41 | 42 | 0 |
| ✅ | `sese.032.001.09` | Securities Settlement Transaction Generation Notification | 2,530 | 41 | 42 | 0 |
| ✅ | `sese.032.001.10` | Securities Settlement Transaction Generation Notification | 2,530 | 41 | 42 | 0 |
| ✅ | `sese.032.001.11` | Securities Settlement Transaction Generation Notification | 2,667 | 72 | 42 | 0 |
| ✅ | `sese.032.001.12` | Securities Settlement Transaction Generation Notification | 2,773 | 76 | 43 | 0 |
| ✅ | `sese.032.001.13` **latest** | Securities Settlement Transaction Generation Notification | 2,794 | 77 | 43 | 0 |
| ✅ | `sese.032.002.06` | Securities Settlement Transaction Generation Notification002 | 2,519 | 40 | 43 | 0 |
| ✅ | `sese.032.002.07` | Securities Settlement Transaction Generation Notification002 | 2,521 | 40 | 43 | 0 |
| ✅ | `sese.032.002.08` | Securities Settlement Transaction Generation Notification002 | 2,536 | 40 | 43 | 0 |
| ✅ | `sese.032.002.09` | Securities Settlement Transaction Generation Notification002 | 2,537 | 40 | 43 | 0 |
| ✅ | `sese.032.002.10` | Securities Settlement Transaction Generation Notification002 | 2,537 | 40 | 43 | 0 |
| ✅ | `sese.032.002.11` **latest** | Securities Settlement Transaction Generation Notification002 | 2,702 | 71 | 43 | 0 |
| ✅ | `sese.033.001.01` | Securities Financing Instruction | 3,105 | 174 | 83 | 0 |
| ✅ | `sese.033.001.02` | Securities Financing Instruction | 3,071 | 181 | 86 | 0 |
| ✅ | `sese.033.001.03` | Securities Financing Instruction | 3,092 | 184 | 85 | 0 |
| ✅ | `sese.033.001.04` | Securities Financing Instruction | 3,150 | 186 | 85 | 0 |
| ✅ | `sese.033.001.05` | Securities Financing Instruction | 3,152 | 187 | 84 | 0 |
| ✅ | `sese.033.001.06` | Securities Financing Instruction | 3,063 | 54 | 57 | 0 |
| ✅ | `sese.033.001.07` | Securities Financing Instruction | 3,063 | 54 | 57 | 0 |
| ✅ | `sese.033.001.08` | Securities Financing Instruction | 3,078 | 54 | 57 | 0 |
| ✅ | `sese.033.001.09` | Securities Financing Instruction | 3,079 | 54 | 57 | 0 |
| ✅ | `sese.033.001.10` | Securities Financing Instruction | 3,079 | 54 | 57 | 0 |
| ✅ | `sese.033.001.11` | Securities Financing Instruction | 3,329 | 105 | 57 | 0 |
| ✅ | `sese.033.001.12` | Securities Financing Instruction | 3,435 | 109 | 58 | 0 |
| ✅ | `sese.033.001.13` **latest** | Securities Financing Instruction | 3,449 | 109 | 58 | 0 |
| ✅ | `sese.033.002.06` | Securities Financing Instruction002 | 3,011 | 54 | 57 | 0 |
| ✅ | `sese.033.002.07` | Securities Financing Instruction002 | 3,011 | 54 | 57 | 0 |
| ✅ | `sese.033.002.08` | Securities Financing Instruction002 | 3,026 | 54 | 57 | 0 |
| ✅ | `sese.033.002.09` | Securities Financing Instruction002 | 3,027 | 54 | 57 | 0 |
| ✅ | `sese.033.002.10` | Securities Financing Instruction002 | 3,027 | 54 | 57 | 0 |
| ✅ | `sese.033.002.11` **latest** | Securities Financing Instruction002 | 3,327 | 105 | 57 | 0 |
| ✅ | `sese.034.001.01` | Securities Financing Status Advice | 1,265 | 51 | 47 | 0 |
| ✅ | `sese.034.001.02` | Securities Financing Status Advice | 1,217 | 55 | 49 | 0 |
| ✅ | `sese.034.001.03` | Securities Financing Status Advice | 1,233 | 55 | 53 | 0 |
| ✅ | `sese.034.001.04` | Securities Financing Status Advice | 1,234 | 56 | 52 | 0 |
| ✅ | `sese.034.001.05` | Securities Financing Status Advice | 1,234 | 56 | 52 | 0 |
| ✅ | `sese.034.001.06` | Securities Financing Status Advice | 1,221 | 25 | 24 | 0 |
| ✅ | `sese.034.001.07` | Securities Financing Status Advice | 1,221 | 25 | 24 | 0 |
| ✅ | `sese.034.001.08` | Securities Financing Status Advice | 1,221 | 25 | 24 | 0 |
| ✅ | `sese.034.001.09` | Securities Financing Status Advice | 1,333 | 48 | 24 | 0 |
| ✅ | `sese.034.001.10` | Securities Financing Status Advice | 1,346 | 48 | 24 | 0 |
| ✅ | `sese.034.001.11` **latest** | Securities Financing Status Advice | 1,382 | 54 | 25 | 0 |
| ✅ | `sese.034.002.06` | Securities Financing Status Advice002 | 1,227 | 25 | 24 | 0 |
| ✅ | `sese.034.002.07` | Securities Financing Status Advice002 | 1,227 | 25 | 24 | 0 |
| ✅ | `sese.034.002.08` | Securities Financing Status Advice002 | 1,227 | 25 | 24 | 0 |
| ✅ | `sese.034.002.09` **latest** | Securities Financing Status Advice002 | 1,361 | 48 | 24 | 0 |
| ✅ | `sese.035.001.01` | Securities Financing Confirmation | 3,033 | 168 | 82 | 0 |
| ✅ | `sese.035.001.02` | Securities Financing Confirmation | 2,987 | 176 | 85 | 0 |
| ✅ | `sese.035.001.03` | Securities Financing Confirmation | 2,996 | 177 | 84 | 0 |
| ✅ | `sese.035.001.04` | Securities Financing Confirmation | 3,052 | 179 | 84 | 0 |
| ✅ | `sese.035.001.05` | Securities Financing Confirmation | 3,054 | 180 | 83 | 0 |
| ✅ | `sese.035.001.06` | Securities Financing Confirmation | 2,965 | 47 | 56 | 0 |
| ✅ | `sese.035.001.07` | Securities Financing Confirmation | 2,965 | 47 | 56 | 0 |
| ✅ | `sese.035.001.08` | Securities Financing Confirmation | 2,980 | 47 | 56 | 0 |
| ✅ | `sese.035.001.09` | Securities Financing Confirmation | 2,981 | 47 | 56 | 0 |
| ✅ | `sese.035.001.10` | Securities Financing Confirmation | 2,981 | 47 | 56 | 0 |
| ✅ | `sese.035.001.11` | Securities Financing Confirmation | 3,229 | 98 | 56 | 0 |
| ✅ | `sese.035.001.12` | Securities Financing Confirmation | 3,335 | 102 | 57 | 0 |
| ✅ | `sese.035.001.13` **latest** | Securities Financing Confirmation | 3,349 | 102 | 57 | 0 |
| ✅ | `sese.035.002.06` | Securities Financing Confirmation002 | 2,907 | 47 | 56 | 0 |
| ✅ | `sese.035.002.07` | Securities Financing Confirmation002 | 2,907 | 47 | 56 | 0 |
| ✅ | `sese.035.002.08` | Securities Financing Confirmation002 | 2,922 | 47 | 56 | 0 |
| ✅ | `sese.035.002.09` | Securities Financing Confirmation002 | 2,923 | 47 | 56 | 0 |
| ✅ | `sese.035.002.10` | Securities Financing Confirmation002 | 2,923 | 47 | 56 | 0 |
| ✅ | `sese.035.002.11` **latest** | Securities Financing Confirmation002 | 3,221 | 98 | 56 | 0 |
| ✅ | `sese.036.001.01` | Securities Financing Modification Instruction | 1,050 | 55 | 33 | 0 |
| ✅ | `sese.036.001.02` | Securities Financing Modification Instruction | 1,002 | 59 | 35 | 0 |
| ✅ | `sese.036.001.03` | Securities Financing Modification Instruction | 1,021 | 61 | 35 | 0 |
| ✅ | `sese.036.001.04` | Securities Financing Modification Instruction | 1,021 | 61 | 35 | 0 |
| ✅ | `sese.036.001.05` | Securities Financing Modification Instruction | 997 | 22 | 22 | 0 |
| ✅ | `sese.036.001.06` | Securities Financing Modification Instruction | 997 | 22 | 22 | 0 |
| ✅ | `sese.036.001.07` | Securities Financing Modification Instruction | 997 | 22 | 22 | 0 |
| ✅ | `sese.036.001.08` | Securities Financing Modification Instruction | 1,109 | 45 | 22 | 0 |
| ✅ | `sese.036.001.09` | Securities Financing Modification Instruction | 1,131 | 45 | 22 | 0 |
| ✅ | `sese.036.001.10` **latest** | Securities Financing Modification Instruction | 1,158 | 49 | 23 | 0 |
| ✅ | `sese.036.002.05` | Securities Financing Modification Instruction002 | 988 | 22 | 22 | 0 |
| ✅ | `sese.036.002.06` | Securities Financing Modification Instruction002 | 988 | 22 | 22 | 0 |
| ✅ | `sese.036.002.07` | Securities Financing Modification Instruction002 | 988 | 22 | 22 | 0 |
| ✅ | `sese.036.002.08` **latest** | Securities Financing Modification Instruction002 | 1,122 | 45 | 22 | 0 |
| ✅ | `sese.037.001.01` | Portfolio Transfer Notification | 1,504 | 82 | 38 | 0 |
| ✅ | `sese.037.001.02` | Portfolio Transfer Notification | 1,458 | 90 | 41 | 0 |
| ✅ | `sese.037.001.03` | Portfolio Transfer Notification | 1,409 | 88 | 39 | 0 |
| ✅ | `sese.037.001.04` | Portfolio Transfer Notification | 1,362 | 21 | 26 | 0 |
| ✅ | `sese.037.001.05` | Portfolio Transfer Notification | 1,370 | 21 | 26 | 0 |
| ✅ | `sese.037.001.06` | Portfolio Transfer Notification | 1,418 | 22 | 26 | 0 |
| ✅ | `sese.037.001.07` | Portfolio Transfer Notification | 1,536 | 45 | 26 | 0 |
| ✅ | `sese.037.001.08` | Portfolio Transfer Notification | 1,542 | 45 | 26 | 0 |
| ✅ | `sese.037.001.09` **latest** | Portfolio Transfer Notification | 1,573 | 49 | 27 | 0 |
| ✅ | `sese.037.002.04` | Portfolio Transfer Notification002 | 1,327 | 21 | 26 | 0 |
| ✅ | `sese.037.002.05` | Portfolio Transfer Notification002 | 1,335 | 21 | 26 | 0 |
| ✅ | `sese.037.002.06` | Portfolio Transfer Notification002 | 1,383 | 22 | 26 | 0 |
| ✅ | `sese.037.002.07` **latest** | Portfolio Transfer Notification002 | 1,523 | 45 | 26 | 0 |
| ✅ | `sese.038.001.01` | Securities Settlement Transaction Modification Request | 8,898 | 482 | 270 | 0 |
| ✅ | `sese.038.001.02` | Securities Settlement Transaction Modification Request | 9,072 | 488 | 270 | 0 |
| ✅ | `sese.038.001.03` | Securities Settlement Transaction Modification Request | 9,078 | 491 | 268 | 0 |
| ✅ | `sese.038.001.04` | Securities Settlement Transaction Modification Request | 8,844 | 117 | 165 | 0 |
| ✅ | `sese.038.001.05` | Securities Settlement Transaction Modification Request | 8,844 | 117 | 165 | 0 |
| ✅ | `sese.038.001.06` | Securities Settlement Transaction Modification Request | 8,889 | 117 | 165 | 0 |
| ✅ | `sese.038.001.07` | Securities Settlement Transaction Modification Request | 8,892 | 117 | 165 | 0 |
| ✅ | `sese.038.001.08` | Securities Settlement Transaction Modification Request | 8,892 | 117 | 165 | 0 |
| ✅ | `sese.038.001.09` | Securities Settlement Transaction Modification Request | 9,686 | 278 | 165 | 0 |
| ✅ | `sese.038.001.10` | Securities Settlement Transaction Modification Request | 9,902 | 278 | 165 | 0 |
| ✅ | `sese.038.001.11` **latest** | Securities Settlement Transaction Modification Request | 10,023 | 294 | 169 | 0 |
| ✅ | `sese.038.002.04` | Securities Settlement Transaction Modification Request002 | 8,615 | 117 | 165 | 0 |
| ✅ | `sese.038.002.05` | Securities Settlement Transaction Modification Request002 | 8,615 | 117 | 165 | 0 |
| ✅ | `sese.038.002.06` | Securities Settlement Transaction Modification Request002 | 8,660 | 117 | 165 | 0 |
| ✅ | `sese.038.002.07` | Securities Settlement Transaction Modification Request002 | 8,663 | 117 | 165 | 0 |
| ✅ | `sese.038.002.08` | Securities Settlement Transaction Modification Request002 | 8,663 | 117 | 165 | 0 |
| ✅ | `sese.038.002.09` **latest** | Securities Settlement Transaction Modification Request002 | 9,617 | 278 | 165 | 0 |
| ✅ | `sese.039.001.01` | Securities Settlement Transaction Modification Request Status Advice | 588 | 31 | 16 | 0 |
| ✅ | `sese.039.001.02` | Securities Settlement Transaction Modification Request Status Advice | 588 | 31 | 16 | 0 |
| ✅ | `sese.039.001.03` | Securities Settlement Transaction Modification Request Status Advice | 588 | 31 | 16 | 0 |
| ✅ | `sese.039.001.04` | Securities Settlement Transaction Modification Request Status Advice | 587 | 14 | 3 | 0 |
| ✅ | `sese.039.001.05` | Securities Settlement Transaction Modification Request Status Advice | 587 | 14 | 3 | 0 |
| ✅ | `sese.039.001.06` | Securities Settlement Transaction Modification Request Status Advice | 698 | 37 | 3 | 0 |
| ✅ | `sese.039.001.07` | Securities Settlement Transaction Modification Request Status Advice | 704 | 37 | 3 | 0 |
| ✅ | `sese.039.001.08` **latest** | Securities Settlement Transaction Modification Request Status Advice | 733 | 41 | 4 | 0 |
| ✅ | `sese.039.002.04` | Securities Settlement Transaction Modification Request Status Advice002 | 520 | 14 | 3 | 0 |
| ✅ | `sese.039.002.05` | Securities Settlement Transaction Modification Request Status Advice002 | 520 | 14 | 3 | 0 |
| ✅ | `sese.039.002.06` **latest** | Securities Settlement Transaction Modification Request Status Advice002 | 653 | 37 | 3 | 0 |
| ✅ | `sese.040.001.01` | Securities Settlement Transaction Counterparty Response | 511 | 28 | 13 | 0 |
| ✅ | `sese.040.001.02` | Securities Settlement Transaction Counterparty Response | 509 | 12 | 2 | 0 |
| ✅ | `sese.040.001.03` | Securities Settlement Transaction Counterparty Response | 509 | 12 | 2 | 0 |
| ✅ | `sese.040.001.04` | Securities Settlement Transaction Counterparty Response | 621 | 35 | 2 | 0 |
| ✅ | `sese.040.001.05` | Securities Settlement Transaction Counterparty Response | 627 | 35 | 2 | 0 |
| ✅ | `sese.040.001.06` **latest** | Securities Settlement Transaction Counterparty Response | 652 | 39 | 3 | 0 |
| ✅ | `sese.040.002.02` | Securities Settlement Transaction Counterparty Response002 | 434 | 12 | 2 | 0 |
| ✅ | `sese.040.002.03` | Securities Settlement Transaction Counterparty Response002 | 434 | 12 | 2 | 0 |
| ✅ | `sese.040.002.04` **latest** | Securities Settlement Transaction Counterparty Response002 | 568 | 35 | 2 | 0 |
| ✅ | `sese.041.001.01` | Buy In Regulatory Advice | 75 | 5 | 3 | 0 |
| ✅ | `sese.041.001.02` **latest** | Buy In Regulatory Advice | 76 | 5 | 3 | 0 |
| ✅ | `sese.042.001.01` | Buy In Regulatory Advice Response | 106 | 5 | 2 | 0 |
| ✅ | `sese.042.001.02` **latest** | Buy In Regulatory Advice Response | 107 | 5 | 2 | 0 |
| ✅ | `sese.043.001.01` | Portfolio Transfer Completion | 3,180 | 19 | 29 | 0 |
| ✅ | `sese.043.001.02` **latest** | Portfolio Transfer Completion | 3,360 | 23 | 32 | 0 |

[All areas](../MessageCoverage.md)
