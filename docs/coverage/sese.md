# sese: Securities Settlement

472 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `sese.001.001.01` | Transfer Out Instruction | 616 | 5 | 5 |
| ✅ | `sese.001.001.02` | Transfer Out Instruction | 668 | 6 | 8 |
| ✅ | `sese.001.001.03` | Transfer Out Instruction | 707 | 6 | 9 |
| ✅ | `sese.001.001.04` | Transfer Out Instruction | 792 | 7 | 9 |
| ✅ | `sese.001.001.05` | Transfer Out Instruction | 897 | 7 | 17 |
| ✅ | `sese.001.001.06` | Transfer Out Instruction | 905 | 7 | 18 |
| ✅ | `sese.001.001.07` | Transfer Out Instruction | 1,122 | 10 | 20 |
| ✅ | `sese.001.001.08` | Transfer Out Instruction | 1,274 | 14 | 26 |
| ✅ | `sese.001.001.09` | Transfer Out Instruction | 1,548 | 16 | 42 |
| ✅ | `sese.001.001.10` **latest** | Transfer Out Instruction | 1,624 | 20 | 43 |
| ✅ | `sese.002.001.01` | Transfer Out Cancellation Instruction | 617 | 5 | 5 |
| ✅ | `sese.002.001.02` | Transfer Out Cancellation Request | 674 | 6 | 8 |
| ✅ | `sese.002.001.03` | Transfer Out Cancellation Request | 699 | 6 | 8 |
| ✅ | `sese.002.001.04` | Transfer Out Cancellation Request | 784 | 6 | 8 |
| ✅ | `sese.002.001.05` | Transfer Out Cancellation Request | 934 | 6 | 17 |
| ✅ | `sese.002.001.06` | Transfer Out Cancellation Request | 942 | 6 | 18 |
| ✅ | `sese.002.001.07` | Transfer Out Cancellation Request | 1,176 | 9 | 20 |
| ✅ | `sese.002.001.08` | Transfer Out Cancellation Request | 138 | 0 | 0 |
| ✅ | `sese.002.001.09` **latest** | Transfer Out Cancellation Request | 138 | 0 | 0 |
| ✅ | `sese.003.001.01` | Transfer Out Confirmation | 698 | 5 | 7 |
| ✅ | `sese.003.001.02` | Transfer Out Confirmation | 680 | 7 | 7 |
| ✅ | `sese.003.001.03` | Transfer Out Confirmation | 717 | 7 | 8 |
| ✅ | `sese.003.001.04` | Transfer Out Confirmation | 808 | 9 | 8 |
| ✅ | `sese.003.001.05` | Transfer Out Confirmation | 916 | 9 | 16 |
| ✅ | `sese.003.001.06` | Transfer Out Confirmation | 924 | 9 | 17 |
| ✅ | `sese.003.001.07` | Transfer Out Confirmation | 1,142 | 11 | 20 |
| ✅ | `sese.003.001.08` | Transfer Out Confirmation | 1,292 | 14 | 26 |
| ✅ | `sese.003.001.09` | Transfer Out Confirmation | 1,567 | 17 | 41 |
| ✅ | `sese.003.001.10` **latest** | Transfer Out Confirmation | 1,643 | 21 | 42 |
| ✅ | `sese.004.001.01` | Reversal Of Transfer Out Confirmation | 698 | 5 | 7 |
| ✅ | `sese.004.001.02` | Reversal Of Transfer Out Confirmation | 685 | 8 | 7 |
| ✅ | `sese.004.001.03` | Reversal Of Transfer Out Confirmation | 708 | 8 | 7 |
| ✅ | `sese.004.001.04` | Reversal Of Transfer Out Confirmation | 797 | 7 | 7 |
| ✅ | `sese.004.001.05` | Reversal Of Transfer Out Confirmation | 949 | 7 | 16 |
| ✅ | `sese.004.001.06` | Reversal Of Transfer Out Confirmation | 957 | 7 | 17 |
| ✅ | `sese.004.001.07` | Reversal Of Transfer Out Confirmation | 1,192 | 9 | 20 |
| ✅ | `sese.004.001.08` | Reversal Of Transfer Out Confirmation | 138 | 0 | 0 |
| ✅ | `sese.004.001.09` **latest** | Reversal Of Transfer Out Confirmation | 139 | 0 | 0 |
| ✅ | `sese.005.001.01` | Transfer In Instruction | 594 | 5 | 3 |
| ✅ | `sese.005.001.02` | Transfer In Instruction | 643 | 6 | 6 |
| ✅ | `sese.005.001.03` | Transfer In Instruction | 680 | 6 | 7 |
| ✅ | `sese.005.001.04` | Transfer In Instruction | 765 | 7 | 7 |
| ✅ | `sese.005.001.05` | Transfer In Instruction | 863 | 7 | 14 |
| ✅ | `sese.005.001.06` | Transfer In Instruction | 871 | 7 | 15 |
| ✅ | `sese.005.001.07` | Transfer In Instruction | 1,083 | 9 | 18 |
| ✅ | `sese.005.001.08` | Transfer In Instruction | 1,274 | 13 | 27 |
| ✅ | `sese.005.001.09` | Transfer In Instruction | 1,549 | 16 | 42 |
| ✅ | `sese.005.001.10` **latest** | Transfer In Instruction | 1,625 | 20 | 43 |
| ✅ | `sese.006.001.01` | Transfer In Cancellation Instruction | 595 | 5 | 3 |
| ✅ | `sese.006.001.02` | Transfer In Cancellation Request | 649 | 6 | 6 |
| ✅ | `sese.006.001.03` | Transfer In Cancellation Request | 674 | 6 | 6 |
| ✅ | `sese.006.001.04` | Transfer In Cancellation Request | 759 | 6 | 6 |
| ✅ | `sese.006.001.05` | Transfer In Cancellation Request | 906 | 6 | 15 |
| ✅ | `sese.006.001.06` | Transfer In Cancellation Request | 914 | 6 | 16 |
| ✅ | `sese.006.001.07` | Transfer In Cancellation Request | 1,143 | 8 | 19 |
| ✅ | `sese.006.001.08` | Transfer In Cancellation Request | 138 | 0 | 0 |
| ✅ | `sese.006.001.09` **latest** | Transfer In Cancellation Request | 139 | 0 | 0 |
| ✅ | `sese.007.001.01` | Transfer In Confirmation | 697 | 5 | 7 |
| ✅ | `sese.007.001.02` | Transfer In Confirmation | 677 | 6 | 7 |
| ✅ | `sese.007.001.03` | Transfer In Confirmation | 714 | 6 | 8 |
| ✅ | `sese.007.001.04` | Transfer In Confirmation | 805 | 8 | 8 |
| ✅ | `sese.007.001.05` | Transfer In Confirmation | 913 | 8 | 16 |
| ✅ | `sese.007.001.06` | Transfer In Confirmation | 921 | 8 | 17 |
| ✅ | `sese.007.001.07` | Transfer In Confirmation | 1,140 | 11 | 20 |
| ✅ | `sese.007.001.08` | Transfer In Confirmation | 1,293 | 14 | 26 |
| ✅ | `sese.007.001.09` | Transfer In Confirmation | 1,568 | 17 | 41 |
| ✅ | `sese.007.001.10` **latest** | Transfer In Confirmation | 1,644 | 21 | 42 |
| ✅ | `sese.008.001.01` | Reversal Of Transfer In Confirmation | 697 | 5 | 7 |
| ✅ | `sese.008.001.02` | Reversal Of Transfer In Confirmation | 682 | 7 | 7 |
| ✅ | `sese.008.001.03` | Reversal Of Transfer In Confirmation | 705 | 7 | 7 |
| ✅ | `sese.008.001.04` | Reversal Of Transfer In Confirmation | 794 | 6 | 7 |
| ✅ | `sese.008.001.05` | Reversal Of Transfer In Confirmation | 946 | 6 | 16 |
| ✅ | `sese.008.001.06` | Reversal Of Transfer In Confirmation | 954 | 6 | 17 |
| ✅ | `sese.008.001.07` | Reversal Of Transfer In Confirmation | 1,189 | 8 | 21 |
| ✅ | `sese.008.001.08` | Reversal Of Transfer In Confirmation | 140 | 0 | 0 |
| ✅ | `sese.008.001.09` **latest** | Reversal Of Transfer In Confirmation | 140 | 0 | 0 |
| ✅ | `sese.009.001.01` | Request For Transfer Status Report | 215 | 0 | 2 |
| ✅ | `sese.009.001.02` | Request For Transfer Status Report | 171 | 0 | 3 |
| ✅ | `sese.009.001.03` | Request For Transfer Status Report | 171 | 0 | 3 |
| ✅ | `sese.009.001.04` | Request For Transfer Status Report | 188 | 1 | 3 |
| ✅ | `sese.009.001.05` | Request For Transfer Status Report | 202 | 2 | 5 |
| ✅ | `sese.009.001.06` | Request For Transfer Status Report | 214 | 2 | 5 |
| ✅ | `sese.009.001.07` | Request For Transfer Status Report | 222 | 2 | 5 |
| ✅ | `sese.009.001.08` | Request For Transfer Status Report | 547 | 1 | 7 |
| ✅ | `sese.009.001.09` **latest** | Request For Transfer Status Report | 585 | 1 | 7 |
| ✅ | `sese.010.001.01` | Transfer Cancellation Status Report | 111 | 1 | 3 |
| ✅ | `sese.010.001.02` | Transfer Cancellation Status Report | 104 | 0 | 6 |
| ✅ | `sese.010.001.03` | Transfer Cancellation Status Report | 134 | 0 | 6 |
| ✅ | `sese.010.001.04` | Transfer Cancellation Status Report | 138 | 1 | 5 |
| ✅ | `sese.010.001.05` | Transfer Cancellation Status Report | 154 | 1 | 5 |
| ✅ | `sese.010.001.06` | Transfer Cancellation Status Report | 160 | 1 | 5 |
| ✅ | `sese.010.001.07` **latest** | Transfer Cancellation Status Report | 160 | 1 | 5 |
| ✅ | `sese.011.001.01` | Transfer Instruction Status Report | 131 | 1 | 7 |
| ✅ | `sese.011.001.02` | Transfer Instruction Status Report | 160 | 0 | 15 |
| ✅ | `sese.011.001.03` | Transfer Instruction Status Report | 190 | 0 | 15 |
| ✅ | `sese.011.001.04` | Transfer Instruction Status Report | 188 | 1 | 14 |
| ✅ | `sese.011.001.05` | Transfer Instruction Status Report | 212 | 1 | 14 |
| ✅ | `sese.011.001.06` | Transfer Instruction Status Report | 372 | 4 | 23 |
| ✅ | `sese.011.001.07` | Transfer Instruction Status Report | 1,082 | 5 | 34 |
| ✅ | `sese.011.001.08` | Transfer Instruction Status Report | 1,084 | 5 | 34 |
| ✅ | `sese.011.001.09` | Transfer Instruction Status Report | 1,580 | 6 | 39 |
| ✅ | `sese.011.001.10` **latest** | Transfer Instruction Status Report | 1,720 | 10 | 40 |
| ✅ | `sese.012.001.02` | PEP Or ISA Or Portfolio Transfer Instruction | 423 | 5 | 5 |
| ✅ | `sese.012.001.03` | Portfolio Transfer Instruction | 456 | 3 | 8 |
| ✅ | `sese.012.001.04` | Portfolio Transfer Instruction | 540 | 3 | 8 |
| ✅ | `sese.012.001.05` | Portfolio Transfer Instruction | 552 | 5 | 6 |
| ✅ | `sese.012.001.06` | Portfolio Transfer Instruction | 553 | 5 | 6 |
| ✅ | `sese.012.001.07` | Portfolio Transfer Instruction | 772 | 7 | 8 |
| ✅ | `sese.012.001.08` | Portfolio Transfer Instruction | 812 | 7 | 8 |
| ✅ | `sese.012.001.09` | Portfolio Transfer Instruction | 2,826 | 17 | 49 |
| ✅ | `sese.012.001.10` | Portfolio Transfer Instruction | 2,947 | 19 | 49 |
| ✅ | `sese.012.001.11` | Portfolio Transfer Instruction | 2,950 | 19 | 49 |
| ✅ | `sese.012.001.12` **latest** | Portfolio Transfer Instruction | 3,129 | 23 | 50 |
| ✅ | `sese.013.001.02` | PEP Or ISA Or Portfolio Transfer Confirmation | 428 | 5 | 5 |
| ✅ | `sese.013.001.03` | Portfolio Transfer Confirmation | 455 | 3 | 7 |
| ✅ | `sese.013.001.04` | Portfolio Transfer Confirmation | 546 | 3 | 8 |
| ✅ | `sese.013.001.05` | Portfolio Transfer Confirmation | 556 | 5 | 6 |
| ✅ | `sese.013.001.06` | Portfolio Transfer Confirmation | 557 | 5 | 6 |
| ✅ | `sese.013.001.07` | Portfolio Transfer Confirmation | 776 | 7 | 8 |
| ✅ | `sese.013.001.08` | Portfolio Transfer Confirmation | 814 | 7 | 8 |
| ✅ | `sese.013.001.09` | Portfolio Transfer Confirmation | 2,976 | 17 | 55 |
| ✅ | `sese.013.001.10` | Portfolio Transfer Confirmation | 3,121 | 18 | 56 |
| ✅ | `sese.013.001.11` | Portfolio Transfer Confirmation | 3,126 | 18 | 56 |
| ✅ | `sese.013.001.12` **latest** | Portfolio Transfer Confirmation | 3,305 | 22 | 57 |
| ✅ | `sese.014.001.02` | PEP Or ISA Or Portfolio Transfer Cancellation Request | 429 | 5 | 5 |
| ✅ | `sese.014.001.03` | Portfolio Transfer Cancellation Request | 447 | 3 | 7 |
| ✅ | `sese.014.001.04` | Portfolio Transfer Cancellation Request | 528 | 0 | 4 |
| ✅ | `sese.014.001.05` | Portfolio Transfer Cancellation Request | 556 | 0 | 5 |
| ✅ | `sese.014.001.06` | Portfolio Transfer Cancellation Request | 557 | 0 | 5 |
| ✅ | `sese.014.001.07` | Portfolio Transfer Cancellation Request | 776 | 2 | 7 |
| ✅ | `sese.014.001.08` | Portfolio Transfer Cancellation Request | 136 | 0 | 0 |
| ✅ | `sese.014.001.09` **latest** | Portfolio Transfer Cancellation Request | 136 | 0 | 0 |
| ✅ | `sese.018.001.01` | PEP Or ISA Or Portfolio Information | 355 | 5 | 4 |
| ✅ | `sese.018.001.02` | Account Holding Information | 383 | 3 | 6 |
| ✅ | `sese.018.001.03` | Account Holding Information | 425 | 3 | 6 |
| ✅ | `sese.018.001.04` | Account Holding Information | 437 | 5 | 4 |
| ✅ | `sese.018.001.05` | Account Holding Information | 432 | 5 | 4 |
| ✅ | `sese.018.001.06` | Account Holding Information | 456 | 5 | 4 |
| ✅ | `sese.018.001.07` | Account Holding Information | 1,910 | 14 | 41 |
| ✅ | `sese.018.001.08` | Account Holding Information | 2,159 | 16 | 43 |
| ✅ | `sese.018.001.09` | Account Holding Information | 2,167 | 16 | 43 |
| ✅ | `sese.018.001.10` **latest** | Account Holding Information | 2,250 | 20 | 44 |
| ✅ | `sese.019.001.01` | Request For PEP Or ISA Or Portfolio Information | 341 | 5 | 3 |
| ✅ | `sese.019.001.02` | Account Holding Information Request | 359 | 3 | 5 |
| ✅ | `sese.019.001.03` | Account Holding Information Request | 369 | 4 | 4 |
| ✅ | `sese.019.001.04` | Account Holding Information Request | 367 | 5 | 3 |
| ✅ | `sese.019.001.05` | Account Holding Information Request | 387 | 5 | 3 |
| ✅ | `sese.019.001.06` | Account Holding Information Request | 1,281 | 7 | 19 |
| ✅ | `sese.019.001.07` | Account Holding Information Request | 1,343 | 9 | 19 |
| ✅ | `sese.019.001.08` | Account Holding Information Request | 1,346 | 9 | 19 |
| ✅ | `sese.019.001.09` **latest** | Account Holding Information Request | 1,372 | 9 | 19 |
| ✅ | `sese.020.001.01` | Securities Transaction Cancellation Request | 556 | 26 | 18 |
| ✅ | `sese.020.001.02` | Securities Transaction Cancellation Request | 506 | 29 | 20 |
| ✅ | `sese.020.001.03` | Securities Transaction Cancellation Request | 506 | 29 | 20 |
| ✅ | `sese.020.001.04` | Securities Transaction Cancellation Request | 507 | 30 | 21 |
| ✅ | `sese.020.001.05` | Securities Transaction Cancellation Request | 515 | 13 | 11 |
| ✅ | `sese.020.001.06` | Securities Transaction Cancellation Request | 515 | 13 | 11 |
| ✅ | `sese.020.001.07` | Securities Transaction Cancellation Request | 627 | 36 | 11 |
| ✅ | `sese.020.001.08` | Securities Transaction Cancellation Request | 634 | 36 | 11 |
| ✅ | `sese.020.001.09` **latest** | Securities Transaction Cancellation Request | 658 | 40 | 12 |
| ✅ | `sese.020.002.05` | Securities Transaction Cancellation Request002 | 442 | 13 | 11 |
| ✅ | `sese.020.002.06` | Securities Transaction Cancellation Request002 | 442 | 13 | 11 |
| ✅ | `sese.020.002.07` **latest** | Securities Transaction Cancellation Request002 | 576 | 36 | 11 |
| ✅ | `sese.021.001.01` | Securities Transaction Status Query | 99 | 3 | 2 |
| ✅ | `sese.021.001.02` | Securities Transaction Status Query | 50 | 3 | 3 |
| ✅ | `sese.021.001.03` | Securities Transaction Status Query | 50 | 3 | 3 |
| ✅ | `sese.021.001.04` | Securities Transaction Status Query | 49 | 0 | 2 |
| ✅ | `sese.021.001.05` | Securities Transaction Status Query | 49 | 0 | 2 |
| ✅ | `sese.021.001.06` | Securities Transaction Status Query | 60 | 3 | 2 |
| ✅ | `sese.021.001.07` | Securities Transaction Status Query | 61 | 3 | 2 |
| ✅ | `sese.021.001.08` **latest** | Securities Transaction Status Query | 61 | 3 | 2 |
| ✅ | `sese.021.002.04` | Securities Transaction Status Query002 | 65 | 0 | 2 |
| ✅ | `sese.021.002.05` | Securities Transaction Status Query002 | 65 | 0 | 2 |
| ✅ | `sese.021.002.06` **latest** | Securities Transaction Status Query002 | 79 | 3 | 2 |
| ✅ | `sese.022.001.01` | Securities Status Or Statement Query Status Advice | 151 | 5 | 7 |
| ✅ | `sese.022.001.02` | Securities Status Or Statement Query Status Advice | 102 | 5 | 8 |
| ✅ | `sese.022.001.03` | Securities Status Or Statement Query Status Advice | 113 | 5 | 8 |
| ✅ | `sese.022.001.04` | Securities Status Or Statement Query Status Advice | 111 | 1 | 5 |
| ✅ | `sese.022.001.05` | Securities Status Or Statement Query Status Advice | 111 | 1 | 5 |
| ✅ | `sese.022.001.06` | Securities Status Or Statement Query Status Advice | 121 | 3 | 5 |
| ✅ | `sese.022.001.07` | Securities Status Or Statement Query Status Advice | 125 | 3 | 6 |
| ✅ | `sese.022.001.08` **latest** | Securities Status Or Statement Query Status Advice | 125 | 3 | 6 |
| ✅ | `sese.022.002.04` | Securities Status Or Statement Query Status Advice002 | 133 | 1 | 5 |
| ✅ | `sese.022.002.05` | Securities Status Or Statement Query Status Advice002 | 133 | 1 | 5 |
| ✅ | `sese.022.002.06` **latest** | Securities Status Or Statement Query Status Advice002 | 145 | 3 | 5 |
| ✅ | `sese.023.001.01` | Securities Settlement Transaction Instruction | 3,009 | 165 | 131 |
| ✅ | `sese.023.001.02` | Securities Settlement Transaction Instruction | 3,050 | 176 | 138 |
| ✅ | `sese.023.001.03` | Securities Settlement Transaction Instruction | 3,001 | 174 | 134 |
| ✅ | `sese.023.001.04` | Securities Settlement Transaction Instruction | 3,062 | 176 | 135 |
| ✅ | `sese.023.001.05` | Securities Settlement Transaction Instruction | 3,064 | 177 | 134 |
| ✅ | `sese.023.001.06` | Securities Settlement Transaction Instruction | 2,980 | 49 | 104 |
| ✅ | `sese.023.001.07` | Securities Settlement Transaction Instruction | 2,980 | 49 | 104 |
| ✅ | `sese.023.001.08` | Securities Settlement Transaction Instruction | 3,000 | 49 | 104 |
| ✅ | `sese.023.001.09` | Securities Settlement Transaction Instruction | 3,001 | 49 | 104 |
| ✅ | `sese.023.001.10` | Securities Settlement Transaction Instruction | 3,001 | 49 | 104 |
| ✅ | `sese.023.001.11` | Securities Settlement Transaction Instruction | 3,251 | 100 | 104 |
| ✅ | `sese.023.001.12` | Securities Settlement Transaction Instruction | 3,357 | 104 | 105 |
| ✅ | `sese.023.001.13` **latest** | Securities Settlement Transaction Instruction | 3,371 | 104 | 106 |
| ✅ | `sese.023.002.06` | Securities Settlement Transaction Instruction002 | 2,932 | 49 | 104 |
| ✅ | `sese.023.002.07` | Securities Settlement Transaction Instruction002 | 2,932 | 49 | 104 |
| ✅ | `sese.023.002.08` | Securities Settlement Transaction Instruction002 | 2,952 | 49 | 104 |
| ✅ | `sese.023.002.09` | Securities Settlement Transaction Instruction002 | 2,953 | 49 | 104 |
| ✅ | `sese.023.002.10` | Securities Settlement Transaction Instruction002 | 2,953 | 49 | 104 |
| ✅ | `sese.023.002.11` **latest** | Securities Settlement Transaction Instruction002 | 3,253 | 100 | 104 |
| ✅ | `sese.024.001.01` | Securities Settlement Transaction Status Advice | 919 | 36 | 73 |
| ✅ | `sese.024.001.02` | Securities Settlement Transaction Status Advice | 882 | 40 | 76 |
| ✅ | `sese.024.001.03` | Securities Settlement Transaction Status Advice | 902 | 40 | 76 |
| ✅ | `sese.024.001.04` | Securities Settlement Transaction Status Advice | 904 | 40 | 76 |
| ✅ | `sese.024.001.05` | Securities Settlement Transaction Status Advice | 905 | 41 | 75 |
| ✅ | `sese.024.001.06` | Securities Settlement Transaction Status Advice | 905 | 41 | 75 |
| ✅ | `sese.024.001.07` | Securities Settlement Transaction Status Advice | 917 | 23 | 50 |
| ✅ | `sese.024.001.08` | Securities Settlement Transaction Status Advice | 919 | 23 | 50 |
| ✅ | `sese.024.001.09` | Securities Settlement Transaction Status Advice | 919 | 23 | 50 |
| ✅ | `sese.024.001.10` | Securities Settlement Transaction Status Advice | 919 | 23 | 50 |
| ✅ | `sese.024.001.11` | Securities Settlement Transaction Status Advice | 919 | 23 | 50 |
| ✅ | `sese.024.001.12` | Securities Settlement Transaction Status Advice | 1,047 | 46 | 50 |
| ✅ | `sese.024.001.13` | Securities Settlement Transaction Status Advice | 1,061 | 46 | 50 |
| ✅ | `sese.024.001.14` **latest** | Securities Settlement Transaction Status Advice | 1,096 | 52 | 51 |
| ✅ | `sese.024.002.07` | Securities Settlement Transaction Status Advice002 | 866 | 23 | 50 |
| ✅ | `sese.024.002.08` | Securities Settlement Transaction Status Advice002 | 868 | 23 | 50 |
| ✅ | `sese.024.002.09` | Securities Settlement Transaction Status Advice002 | 868 | 23 | 50 |
| ✅ | `sese.024.002.10` | Securities Settlement Transaction Status Advice002 | 868 | 23 | 50 |
| ✅ | `sese.024.002.11` | Securities Settlement Transaction Status Advice002 | 868 | 23 | 50 |
| ✅ | `sese.024.002.12` **latest** | Securities Settlement Transaction Status Advice002 | 1,019 | 46 | 50 |
| ✅ | `sese.025.001.01` | Securities Settlement Transaction Confirmation | 2,954 | 163 | 125 |
| ✅ | `sese.025.001.02` | Securities Settlement Transaction Confirmation | 2,996 | 177 | 132 |
| ✅ | `sese.025.001.03` | Securities Settlement Transaction Confirmation | 2,947 | 175 | 128 |
| ✅ | `sese.025.001.04` | Securities Settlement Transaction Confirmation | 3,006 | 177 | 129 |
| ✅ | `sese.025.001.05` | Securities Settlement Transaction Confirmation | 3,008 | 178 | 128 |
| ✅ | `sese.025.001.06` | Securities Settlement Transaction Confirmation | 2,926 | 43 | 98 |
| ✅ | `sese.025.001.07` | Securities Settlement Transaction Confirmation | 2,926 | 43 | 98 |
| ✅ | `sese.025.001.08` | Securities Settlement Transaction Confirmation | 2,941 | 43 | 98 |
| ✅ | `sese.025.001.09` | Securities Settlement Transaction Confirmation | 2,942 | 43 | 98 |
| ✅ | `sese.025.001.10` | Securities Settlement Transaction Confirmation | 2,942 | 43 | 98 |
| ✅ | `sese.025.001.11` | Securities Settlement Transaction Confirmation | 3,193 | 94 | 98 |
| ✅ | `sese.025.001.12` | Securities Settlement Transaction Confirmation | 3,299 | 98 | 99 |
| ✅ | `sese.025.001.13` **latest** | Securities Settlement Transaction Confirmation | 3,313 | 98 | 99 |
| ✅ | `sese.025.002.06` | Securities Settlement Transaction Confirmation002 | 2,874 | 43 | 98 |
| ✅ | `sese.025.002.07` | Securities Settlement Transaction Confirmation002 | 2,874 | 43 | 98 |
| ✅ | `sese.025.002.08` | Securities Settlement Transaction Confirmation002 | 2,889 | 43 | 98 |
| ✅ | `sese.025.002.09` | Securities Settlement Transaction Confirmation002 | 2,890 | 43 | 98 |
| ✅ | `sese.025.002.10` | Securities Settlement Transaction Confirmation002 | 2,890 | 43 | 98 |
| ✅ | `sese.025.002.11` **latest** | Securities Settlement Transaction Confirmation002 | 3,192 | 94 | 98 |
| ✅ | `sese.026.001.01` | Securities Settlement Transaction Reversal Advice | 2,957 | 164 | 123 |
| ✅ | `sese.026.001.02` | Securities Settlement Transaction Reversal Advice | 2,999 | 178 | 130 |
| ✅ | `sese.026.001.03` | Securities Settlement Transaction Reversal Advice | 2,950 | 176 | 126 |
| ✅ | `sese.026.001.04` | Securities Settlement Transaction Reversal Advice | 2,952 | 177 | 125 |
| ✅ | `sese.026.001.05` | Securities Settlement Transaction Reversal Advice | 2,860 | 42 | 94 |
| ✅ | `sese.026.001.06` | Securities Settlement Transaction Reversal Advice | 2,860 | 42 | 94 |
| ✅ | `sese.026.001.07` | Securities Settlement Transaction Reversal Advice | 2,875 | 42 | 94 |
| ✅ | `sese.026.001.08` | Securities Settlement Transaction Reversal Advice | 2,876 | 42 | 94 |
| ✅ | `sese.026.001.09` | Securities Settlement Transaction Reversal Advice | 2,876 | 42 | 94 |
| ✅ | `sese.026.001.10` | Securities Settlement Transaction Reversal Advice | 3,126 | 93 | 94 |
| ✅ | `sese.026.001.11` | Securities Settlement Transaction Reversal Advice | 3,223 | 97 | 95 |
| ✅ | `sese.026.001.12` **latest** | Securities Settlement Transaction Reversal Advice | 3,237 | 97 | 95 |
| ✅ | `sese.026.002.05` | Securities Settlement Transaction Reversal Advice002 | 2,806 | 42 | 94 |
| ✅ | `sese.026.002.06` | Securities Settlement Transaction Reversal Advice002 | 2,806 | 42 | 94 |
| ✅ | `sese.026.002.07` | Securities Settlement Transaction Reversal Advice002 | 2,821 | 42 | 94 |
| ✅ | `sese.026.002.08` | Securities Settlement Transaction Reversal Advice002 | 2,822 | 42 | 94 |
| ✅ | `sese.026.002.09` | Securities Settlement Transaction Reversal Advice002 | 2,822 | 42 | 94 |
| ✅ | `sese.026.002.10` **latest** | Securities Settlement Transaction Reversal Advice002 | 3,123 | 93 | 94 |
| ✅ | `sese.027.001.01` | Securities Transaction Cancellation Request Status Advice | 638 | 28 | 29 |
| ✅ | `sese.027.001.02` | Securities Transaction Cancellation Request Status Advice | 590 | 32 | 35 |
| ✅ | `sese.027.001.03` | Securities Transaction Cancellation Request Status Advice | 590 | 32 | 35 |
| ✅ | `sese.027.001.04` | Securities Transaction Cancellation Request Status Advice | 590 | 32 | 35 |
| ✅ | `sese.027.001.05` | Securities Transaction Cancellation Request Status Advice | 587 | 13 | 22 |
| ✅ | `sese.027.001.06` | Securities Transaction Cancellation Request Status Advice | 587 | 13 | 22 |
| ✅ | `sese.027.001.07` | Securities Transaction Cancellation Request Status Advice | 699 | 36 | 22 |
| ✅ | `sese.027.001.08` | Securities Transaction Cancellation Request Status Advice | 706 | 36 | 22 |
| ✅ | `sese.027.001.09` **latest** | Securities Transaction Cancellation Request Status Advice | 733 | 40 | 23 |
| ✅ | `sese.027.002.05` | Securities Transaction Cancellation Request Status Advice002 | 523 | 13 | 22 |
| ✅ | `sese.027.002.06` | Securities Transaction Cancellation Request Status Advice002 | 523 | 13 | 22 |
| ✅ | `sese.027.002.07` **latest** | Securities Transaction Cancellation Request Status Advice002 | 658 | 36 | 22 |
| ✅ | `sese.028.001.01` | Securities Settlement Transaction Allegement Notification | 2,116 | 120 | 88 |
| ✅ | `sese.028.001.02` | Securities Settlement Transaction Allegement Notification | 1,680 | 93 | 82 |
| ✅ | `sese.028.001.03` | Securities Settlement Transaction Allegement Notification | 1,650 | 93 | 78 |
| ✅ | `sese.028.001.04` | Securities Settlement Transaction Allegement Notification | 1,651 | 94 | 77 |
| ✅ | `sese.028.001.05` | Securities Settlement Transaction Allegement Notification | 1,617 | 29 | 63 |
| ✅ | `sese.028.001.06` | Securities Settlement Transaction Allegement Notification | 1,617 | 29 | 63 |
| ✅ | `sese.028.001.07` | Securities Settlement Transaction Allegement Notification | 1,617 | 29 | 63 |
| ✅ | `sese.028.001.08` | Securities Settlement Transaction Allegement Notification | 1,617 | 29 | 63 |
| ✅ | `sese.028.001.09` | Securities Settlement Transaction Allegement Notification | 1,617 | 29 | 63 |
| ✅ | `sese.028.001.10` | Securities Settlement Transaction Allegement Notification | 1,735 | 52 | 63 |
| ✅ | `sese.028.001.11` | Securities Settlement Transaction Allegement Notification | 1,793 | 52 | 63 |
| ✅ | `sese.028.001.12` **latest** | Securities Settlement Transaction Allegement Notification | 1,824 | 56 | 64 |
| ✅ | `sese.028.002.05` | Securities Settlement Transaction Allegement Notification002 | 1,572 | 29 | 63 |
| ✅ | `sese.028.002.06` | Securities Settlement Transaction Allegement Notification002 | 1,572 | 29 | 63 |
| ✅ | `sese.028.002.07` | Securities Settlement Transaction Allegement Notification002 | 1,572 | 29 | 63 |
| ✅ | `sese.028.002.08` | Securities Settlement Transaction Allegement Notification002 | 1,572 | 29 | 63 |
| ✅ | `sese.028.002.09` | Securities Settlement Transaction Allegement Notification002 | 1,572 | 29 | 63 |
| ✅ | `sese.028.002.10` **latest** | Securities Settlement Transaction Allegement Notification002 | 1,712 | 52 | 63 |
| ✅ | `sese.029.001.01` | Securities Settlement Allegement Removal Advice | 531 | 28 | 16 |
| ✅ | `sese.029.001.02` | Securities Settlement Allegement Removal Advice | 480 | 31 | 18 |
| ✅ | `sese.029.001.03` | Securities Settlement Allegement Removal Advice | 480 | 31 | 18 |
| ✅ | `sese.029.001.04` | Securities Settlement Allegement Removal Advice | 477 | 12 | 7 |
| ✅ | `sese.029.001.05` | Securities Settlement Allegement Removal Advice | 477 | 12 | 7 |
| ✅ | `sese.029.001.06` | Securities Settlement Allegement Removal Advice | 589 | 35 | 7 |
| ✅ | `sese.029.001.07` | Securities Settlement Allegement Removal Advice | 595 | 35 | 7 |
| ✅ | `sese.029.001.08` **latest** | Securities Settlement Allegement Removal Advice | 619 | 39 | 8 |
| ✅ | `sese.029.002.04` | Securities Settlement Allegement Removal Advice002 | 399 | 12 | 7 |
| ✅ | `sese.029.002.05` | Securities Settlement Allegement Removal Advice002 | 399 | 12 | 7 |
| ✅ | `sese.029.002.06` **latest** | Securities Settlement Allegement Removal Advice002 | 534 | 35 | 7 |
| ✅ | `sese.030.001.01` | Securities Settlement Conditions Modification Request | 306 | 14 | 14 |
| ✅ | `sese.030.001.02` | Securities Settlement Conditions Modification Request | 282 | 18 | 17 |
| ✅ | `sese.030.001.03` | Securities Settlement Conditions Modification Request | 282 | 18 | 17 |
| ✅ | `sese.030.001.04` | Securities Settlement Conditions Modification Request | 282 | 18 | 17 |
| ✅ | `sese.030.001.05` | Securities Settlement Conditions Modification Request | 314 | 13 | 23 |
| ✅ | `sese.030.001.06` | Securities Settlement Conditions Modification Request | 314 | 6 | 18 |
| ✅ | `sese.030.001.07` | Securities Settlement Conditions Modification Request | 277 | 6 | 12 |
| ✅ | `sese.030.001.08` | Securities Settlement Conditions Modification Request | 281 | 6 | 13 |
| ✅ | `sese.030.001.09` | Securities Settlement Conditions Modification Request | 326 | 15 | 13 |
| ✅ | `sese.030.001.10` **latest** | Securities Settlement Conditions Modification Request | 329 | 15 | 13 |
| ✅ | `sese.030.002.06` | Securities Settlement Conditions Modification Request002 | 322 | 6 | 18 |
| ✅ | `sese.030.002.07` | Securities Settlement Conditions Modification Request002 | 282 | 6 | 12 |
| ✅ | `sese.030.002.08` | Securities Settlement Conditions Modification Request002 | 287 | 6 | 13 |
| ✅ | `sese.030.002.09` **latest** | Securities Settlement Conditions Modification Request002 | 342 | 15 | 13 |
| ✅ | `sese.031.001.01` | Securities Settlement Condition Modification Status Advice | 237 | 12 | 20 |
| ✅ | `sese.031.001.02` | Securities Settlement Condition Modification Status Advice | 212 | 12 | 22 |
| ✅ | `sese.031.001.03` | Securities Settlement Condition Modification Status Advice | 217 | 12 | 22 |
| ✅ | `sese.031.001.04` | Securities Settlement Condition Modification Status Advice | 217 | 12 | 22 |
| ✅ | `sese.031.001.05` | Securities Settlement Condition Modification Status Advice | 212 | 7 | 22 |
| ✅ | `sese.031.001.06` | Securities Settlement Condition Modification Status Advice | 212 | 7 | 22 |
| ✅ | `sese.031.001.07` | Securities Settlement Condition Modification Status Advice | 210 | 3 | 17 |
| ✅ | `sese.031.001.08` | Securities Settlement Condition Modification Status Advice | 213 | 3 | 18 |
| ✅ | `sese.031.001.09` | Securities Settlement Condition Modification Status Advice | 225 | 5 | 18 |
| ✅ | `sese.031.001.10` | Securities Settlement Condition Modification Status Advice | 228 | 5 | 18 |
| ✅ | `sese.031.001.11` **latest** | Securities Settlement Condition Modification Status Advice | 233 | 6 | 18 |
| ✅ | `sese.031.002.07` | Securities Settlement Condition Modification Status Advice002 | 237 | 3 | 17 |
| ✅ | `sese.031.002.08` | Securities Settlement Condition Modification Status Advice002 | 241 | 3 | 18 |
| ✅ | `sese.031.002.09` **latest** | Securities Settlement Condition Modification Status Advice002 | 257 | 5 | 18 |
| ✅ | `sese.032.001.01` | Securities Settlement Transaction Generation Notification | 2,428 | 129 | 130 |
| ✅ | `sese.032.001.02` | Securities Settlement Transaction Generation Notification | 2,470 | 141 | 137 |
| ✅ | `sese.032.001.03` | Securities Settlement Transaction Generation Notification | 2,436 | 139 | 133 |
| ✅ | `sese.032.001.04` | Securities Settlement Transaction Generation Notification | 2,493 | 141 | 134 |
| ✅ | `sese.032.001.05` | Securities Settlement Transaction Generation Notification | 2,495 | 142 | 133 |
| ✅ | `sese.032.001.06` | Securities Settlement Transaction Generation Notification | 2,421 | 40 | 104 |
| ✅ | `sese.032.001.07` | Securities Settlement Transaction Generation Notification | 2,424 | 41 | 103 |
| ✅ | `sese.032.001.08` | Securities Settlement Transaction Generation Notification | 2,439 | 41 | 103 |
| ✅ | `sese.032.001.09` | Securities Settlement Transaction Generation Notification | 2,440 | 41 | 103 |
| ✅ | `sese.032.001.10` | Securities Settlement Transaction Generation Notification | 2,440 | 41 | 103 |
| ✅ | `sese.032.001.11` | Securities Settlement Transaction Generation Notification | 2,577 | 72 | 103 |
| ✅ | `sese.032.001.12` | Securities Settlement Transaction Generation Notification | 2,682 | 76 | 104 |
| ✅ | `sese.032.001.13` **latest** | Securities Settlement Transaction Generation Notification | 2,703 | 77 | 104 |
| ✅ | `sese.032.002.06` | Securities Settlement Transaction Generation Notification002 | 2,429 | 40 | 104 |
| ✅ | `sese.032.002.07` | Securities Settlement Transaction Generation Notification002 | 2,431 | 40 | 104 |
| ✅ | `sese.032.002.08` | Securities Settlement Transaction Generation Notification002 | 2,446 | 40 | 104 |
| ✅ | `sese.032.002.09` | Securities Settlement Transaction Generation Notification002 | 2,447 | 40 | 104 |
| ✅ | `sese.032.002.10` | Securities Settlement Transaction Generation Notification002 | 2,447 | 40 | 104 |
| ✅ | `sese.032.002.11` **latest** | Securities Settlement Transaction Generation Notification002 | 2,612 | 71 | 104 |
| ✅ | `sese.033.001.01` | Securities Financing Instruction | 3,024 | 174 | 119 |
| ✅ | `sese.033.001.02` | Securities Financing Instruction | 2,988 | 181 | 122 |
| ✅ | `sese.033.001.03` | Securities Financing Instruction | 3,010 | 184 | 119 |
| ✅ | `sese.033.001.04` | Securities Financing Instruction | 3,067 | 186 | 120 |
| ✅ | `sese.033.001.05` | Securities Financing Instruction | 3,069 | 187 | 119 |
| ✅ | `sese.033.001.06` | Securities Financing Instruction | 2,980 | 54 | 92 |
| ✅ | `sese.033.001.07` | Securities Financing Instruction | 2,980 | 54 | 92 |
| ✅ | `sese.033.001.08` | Securities Financing Instruction | 2,995 | 54 | 92 |
| ✅ | `sese.033.001.09` | Securities Financing Instruction | 2,996 | 54 | 92 |
| ✅ | `sese.033.001.10` | Securities Financing Instruction | 2,996 | 54 | 92 |
| ✅ | `sese.033.001.11` | Securities Financing Instruction | 3,246 | 105 | 92 |
| ✅ | `sese.033.001.12` | Securities Financing Instruction | 3,351 | 109 | 93 |
| ✅ | `sese.033.001.13` **latest** | Securities Financing Instruction | 3,365 | 109 | 93 |
| ✅ | `sese.033.002.06` | Securities Financing Instruction002 | 2,928 | 54 | 92 |
| ✅ | `sese.033.002.07` | Securities Financing Instruction002 | 2,928 | 54 | 92 |
| ✅ | `sese.033.002.08` | Securities Financing Instruction002 | 2,943 | 54 | 92 |
| ✅ | `sese.033.002.09` | Securities Financing Instruction002 | 2,944 | 54 | 92 |
| ✅ | `sese.033.002.10` | Securities Financing Instruction002 | 2,944 | 54 | 92 |
| ✅ | `sese.033.002.11` **latest** | Securities Financing Instruction002 | 3,244 | 105 | 92 |
| ✅ | `sese.034.001.01` | Securities Financing Status Advice | 1,206 | 51 | 88 |
| ✅ | `sese.034.001.02` | Securities Financing Status Advice | 1,157 | 55 | 90 |
| ✅ | `sese.034.001.03` | Securities Financing Status Advice | 1,177 | 55 | 90 |
| ✅ | `sese.034.001.04` | Securities Financing Status Advice | 1,178 | 56 | 89 |
| ✅ | `sese.034.001.05` | Securities Financing Status Advice | 1,178 | 56 | 89 |
| ✅ | `sese.034.001.06` | Securities Financing Status Advice | 1,165 | 25 | 61 |
| ✅ | `sese.034.001.07` | Securities Financing Status Advice | 1,165 | 25 | 61 |
| ✅ | `sese.034.001.08` | Securities Financing Status Advice | 1,165 | 25 | 61 |
| ✅ | `sese.034.001.09` | Securities Financing Status Advice | 1,277 | 48 | 61 |
| ✅ | `sese.034.001.10` | Securities Financing Status Advice | 1,290 | 48 | 61 |
| ✅ | `sese.034.001.11` **latest** | Securities Financing Status Advice | 1,325 | 54 | 62 |
| ✅ | `sese.034.002.06` | Securities Financing Status Advice002 | 1,171 | 25 | 61 |
| ✅ | `sese.034.002.07` | Securities Financing Status Advice002 | 1,171 | 25 | 61 |
| ✅ | `sese.034.002.08` | Securities Financing Status Advice002 | 1,171 | 25 | 61 |
| ✅ | `sese.034.002.09` **latest** | Securities Financing Status Advice002 | 1,305 | 48 | 61 |
| ✅ | `sese.035.001.01` | Securities Financing Confirmation | 2,955 | 168 | 116 |
| ✅ | `sese.035.001.02` | Securities Financing Confirmation | 2,907 | 176 | 119 |
| ✅ | `sese.035.001.03` | Securities Financing Confirmation | 2,917 | 177 | 116 |
| ✅ | `sese.035.001.04` | Securities Financing Confirmation | 2,972 | 179 | 117 |
| ✅ | `sese.035.001.05` | Securities Financing Confirmation | 2,974 | 180 | 116 |
| ✅ | `sese.035.001.06` | Securities Financing Confirmation | 2,885 | 47 | 89 |
| ✅ | `sese.035.001.07` | Securities Financing Confirmation | 2,885 | 47 | 89 |
| ✅ | `sese.035.001.08` | Securities Financing Confirmation | 2,900 | 47 | 89 |
| ✅ | `sese.035.001.09` | Securities Financing Confirmation | 2,901 | 47 | 89 |
| ✅ | `sese.035.001.10` | Securities Financing Confirmation | 2,901 | 47 | 89 |
| ✅ | `sese.035.001.11` | Securities Financing Confirmation | 3,149 | 98 | 89 |
| ✅ | `sese.035.001.12` | Securities Financing Confirmation | 3,254 | 102 | 90 |
| ✅ | `sese.035.001.13` **latest** | Securities Financing Confirmation | 3,268 | 102 | 90 |
| ✅ | `sese.035.002.06` | Securities Financing Confirmation002 | 2,827 | 47 | 89 |
| ✅ | `sese.035.002.07` | Securities Financing Confirmation002 | 2,827 | 47 | 89 |
| ✅ | `sese.035.002.08` | Securities Financing Confirmation002 | 2,842 | 47 | 89 |
| ✅ | `sese.035.002.09` | Securities Financing Confirmation002 | 2,843 | 47 | 89 |
| ✅ | `sese.035.002.10` | Securities Financing Confirmation002 | 2,843 | 47 | 89 |
| ✅ | `sese.035.002.11` **latest** | Securities Financing Confirmation002 | 3,141 | 98 | 89 |
| ✅ | `sese.036.001.01` | Securities Financing Modification Instruction | 1,020 | 55 | 45 |
| ✅ | `sese.036.001.02` | Securities Financing Modification Instruction | 971 | 59 | 47 |
| ✅ | `sese.036.001.03` | Securities Financing Modification Instruction | 990 | 61 | 47 |
| ✅ | `sese.036.001.04` | Securities Financing Modification Instruction | 990 | 61 | 47 |
| ✅ | `sese.036.001.05` | Securities Financing Modification Instruction | 966 | 22 | 34 |
| ✅ | `sese.036.001.06` | Securities Financing Modification Instruction | 966 | 22 | 34 |
| ✅ | `sese.036.001.07` | Securities Financing Modification Instruction | 966 | 22 | 34 |
| ✅ | `sese.036.001.08` | Securities Financing Modification Instruction | 1,078 | 45 | 34 |
| ✅ | `sese.036.001.09` | Securities Financing Modification Instruction | 1,100 | 45 | 34 |
| ✅ | `sese.036.001.10` **latest** | Securities Financing Modification Instruction | 1,126 | 49 | 35 |
| ✅ | `sese.036.002.05` | Securities Financing Modification Instruction002 | 957 | 22 | 34 |
| ✅ | `sese.036.002.06` | Securities Financing Modification Instruction002 | 957 | 22 | 34 |
| ✅ | `sese.036.002.07` | Securities Financing Modification Instruction002 | 957 | 22 | 34 |
| ✅ | `sese.036.002.08` **latest** | Securities Financing Modification Instruction002 | 1,091 | 45 | 34 |
| ✅ | `sese.037.001.01` | Portfolio Transfer Notification | 1,463 | 82 | 60 |
| ✅ | `sese.037.001.02` | Portfolio Transfer Notification | 1,415 | 90 | 63 |
| ✅ | `sese.037.001.03` | Portfolio Transfer Notification | 1,368 | 88 | 59 |
| ✅ | `sese.037.001.04` | Portfolio Transfer Notification | 1,321 | 21 | 46 |
| ✅ | `sese.037.001.05` | Portfolio Transfer Notification | 1,328 | 21 | 47 |
| ✅ | `sese.037.001.06` | Portfolio Transfer Notification | 1,371 | 22 | 52 |
| ✅ | `sese.037.001.07` | Portfolio Transfer Notification | 1,489 | 45 | 52 |
| ✅ | `sese.037.001.08` | Portfolio Transfer Notification | 1,495 | 45 | 52 |
| ✅ | `sese.037.001.09` **latest** | Portfolio Transfer Notification | 1,525 | 49 | 53 |
| ✅ | `sese.037.002.04` | Portfolio Transfer Notification002 | 1,286 | 21 | 46 |
| ✅ | `sese.037.002.05` | Portfolio Transfer Notification002 | 1,293 | 21 | 47 |
| ✅ | `sese.037.002.06` | Portfolio Transfer Notification002 | 1,336 | 22 | 52 |
| ✅ | `sese.037.002.07` **latest** | Portfolio Transfer Notification002 | 1,476 | 45 | 52 |
| ✅ | `sese.038.001.01` | Securities Settlement Transaction Modification Request | 8,665 | 479 | 368 |
| ✅ | `sese.038.001.02` | Securities Settlement Transaction Modification Request | 8,836 | 485 | 371 |
| ✅ | `sese.038.001.03` | Securities Settlement Transaction Modification Request | 8,842 | 488 | 369 |
| ✅ | `sese.038.001.04` | Securities Settlement Transaction Modification Request | 8,608 | 114 | 274 |
| ✅ | `sese.038.001.05` | Securities Settlement Transaction Modification Request | 8,608 | 114 | 274 |
| ✅ | `sese.038.001.06` | Securities Settlement Transaction Modification Request | 8,653 | 114 | 274 |
| ✅ | `sese.038.001.07` | Securities Settlement Transaction Modification Request | 8,656 | 114 | 274 |
| ✅ | `sese.038.001.08` | Securities Settlement Transaction Modification Request | 8,656 | 114 | 274 |
| ✅ | `sese.038.001.09` | Securities Settlement Transaction Modification Request | 9,450 | 275 | 274 |
| ✅ | `sese.038.001.10` | Securities Settlement Transaction Modification Request | 9,666 | 275 | 274 |
| ✅ | `sese.038.001.11` **latest** | Securities Settlement Transaction Modification Request | 9,783 | 291 | 278 |
| ✅ | `sese.038.002.04` | Securities Settlement Transaction Modification Request002 | 8,379 | 114 | 274 |
| ✅ | `sese.038.002.05` | Securities Settlement Transaction Modification Request002 | 8,379 | 114 | 274 |
| ✅ | `sese.038.002.06` | Securities Settlement Transaction Modification Request002 | 8,424 | 114 | 274 |
| ✅ | `sese.038.002.07` | Securities Settlement Transaction Modification Request002 | 8,427 | 114 | 274 |
| ✅ | `sese.038.002.08` | Securities Settlement Transaction Modification Request002 | 8,427 | 114 | 274 |
| ✅ | `sese.038.002.09` **latest** | Securities Settlement Transaction Modification Request002 | 9,381 | 275 | 274 |
| ✅ | `sese.039.001.01` | Securities Settlement Transaction Modification Request Status Advice | 570 | 31 | 33 |
| ✅ | `sese.039.001.02` | Securities Settlement Transaction Modification Request Status Advice | 570 | 31 | 33 |
| ✅ | `sese.039.001.03` | Securities Settlement Transaction Modification Request Status Advice | 570 | 31 | 33 |
| ✅ | `sese.039.001.04` | Securities Settlement Transaction Modification Request Status Advice | 569 | 14 | 20 |
| ✅ | `sese.039.001.05` | Securities Settlement Transaction Modification Request Status Advice | 569 | 14 | 20 |
| ✅ | `sese.039.001.06` | Securities Settlement Transaction Modification Request Status Advice | 680 | 37 | 20 |
| ✅ | `sese.039.001.07` | Securities Settlement Transaction Modification Request Status Advice | 686 | 37 | 20 |
| ✅ | `sese.039.001.08` **latest** | Securities Settlement Transaction Modification Request Status Advice | 714 | 41 | 21 |
| ✅ | `sese.039.002.04` | Securities Settlement Transaction Modification Request Status Advice002 | 502 | 14 | 20 |
| ✅ | `sese.039.002.05` | Securities Settlement Transaction Modification Request Status Advice002 | 502 | 14 | 20 |
| ✅ | `sese.039.002.06` **latest** | Securities Settlement Transaction Modification Request Status Advice002 | 635 | 37 | 20 |
| ✅ | `sese.040.001.01` | Securities Settlement Transaction Counterparty Response | 499 | 28 | 24 |
| ✅ | `sese.040.001.02` | Securities Settlement Transaction Counterparty Response | 497 | 12 | 13 |
| ✅ | `sese.040.001.03` | Securities Settlement Transaction Counterparty Response | 497 | 12 | 13 |
| ✅ | `sese.040.001.04` | Securities Settlement Transaction Counterparty Response | 609 | 35 | 13 |
| ✅ | `sese.040.001.05` | Securities Settlement Transaction Counterparty Response | 615 | 35 | 13 |
| ✅ | `sese.040.001.06` **latest** | Securities Settlement Transaction Counterparty Response | 639 | 39 | 14 |
| ✅ | `sese.040.002.02` | Securities Settlement Transaction Counterparty Response002 | 422 | 12 | 13 |
| ✅ | `sese.040.002.03` | Securities Settlement Transaction Counterparty Response002 | 422 | 12 | 13 |
| ✅ | `sese.040.002.04` **latest** | Securities Settlement Transaction Counterparty Response002 | 556 | 35 | 13 |
| ✅ | `sese.041.001.01` | Buy In Regulatory Advice | 72 | 5 | 4 |
| ✅ | `sese.041.001.02` **latest** | Buy In Regulatory Advice | 73 | 5 | 4 |
| ✅ | `sese.042.001.01` | Buy In Regulatory Advice Response | 99 | 5 | 8 |
| ✅ | `sese.042.001.02` **latest** | Buy In Regulatory Advice Response | 100 | 5 | 8 |
| ✅ | `sese.043.001.01` | Portfolio Transfer Completion | 3,126 | 18 | 56 |
| ✅ | `sese.043.001.02` **latest** | Portfolio Transfer Completion | 3,305 | 22 | 57 |

[All areas](../MessageCoverage.md)
