# acmt: Account Management

158 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `acmt.001.001.02` | Account Opening Instruction | 4,685 | 31 | 86 |
| ✅ | `acmt.001.001.03` | Account Opening Instruction | 5,842 | 51 | 198 |
| ✅ | `acmt.001.001.04` | Account Opening Instruction | 6,085 | 59 | 227 |
| ✅ | `acmt.001.001.05` | Account Opening Instruction | 6,740 | 59 | 287 |
| ✅ | `acmt.001.001.06` | Account Opening Instruction | 9,334 | 54 | 436 |
| ✅ | `acmt.001.001.07` | Account Opening Instruction | 12,135 | 73 | 622 |
| ✅ | `acmt.001.001.08` **latest** | Account Opening Instruction | 12,467 | 89 | 654 |
| ✅ | `acmt.002.001.02` | Account Details Confirmation | 4,748 | 31 | 89 |
| ✅ | `acmt.002.001.03` | Account Details Confirmation | 5,905 | 51 | 201 |
| ✅ | `acmt.002.001.04` | Account Details Confirmation | 6,148 | 59 | 230 |
| ✅ | `acmt.002.001.05` | Account Details Confirmation | 6,762 | 59 | 286 |
| ✅ | `acmt.002.001.06` | Account Details Confirmation | 9,346 | 54 | 437 |
| ✅ | `acmt.002.001.07` | Account Details Confirmation | 12,235 | 82 | 636 |
| ✅ | `acmt.002.001.08` **latest** | Account Details Confirmation | 12,567 | 98 | 668 |
| ✅ | `acmt.003.001.02` | Account Modification Instruction | 4,947 | 29 | 166 |
| ✅ | `acmt.003.001.03` | Account Modification Instruction | 6,032 | 50 | 222 |
| ✅ | `acmt.003.001.04` | Account Modification Instruction | 6,390 | 57 | 308 |
| ✅ | `acmt.003.001.05` | Account Modification Instruction | 6,990 | 58 | 367 |
| ✅ | `acmt.003.001.06` | Account Modification Instruction | 9,630 | 53 | 507 |
| ✅ | `acmt.003.001.07` | Account Modification Instruction | 12,464 | 75 | 704 |
| ✅ | `acmt.003.001.08` **latest** | Account Modification Instruction | 12,795 | 91 | 736 |
| ✅ | `acmt.005.001.02` | Request For Account Management Status Report | 110 | 1 | 2 |
| ✅ | `acmt.005.001.03` | Request For Account Management Status Report | 118 | 1 | 2 |
| ✅ | `acmt.005.001.04` | Request For Account Management Status Report | 117 | 1 | 2 |
| ✅ | `acmt.005.001.05` | Request For Account Management Status Report | 122 | 1 | 2 |
| ✅ | `acmt.005.001.06` **latest** | Request For Account Management Status Report | 123 | 1 | 2 |
| ✅ | `acmt.006.001.02` | Account Management Status Report | 36 | 0 | 2 |
| ✅ | `acmt.006.001.03` | Account Management Status Report | 42 | 0 | 2 |
| ✅ | `acmt.006.001.04` | Account Management Status Report | 51 | 0 | 3 |
| ✅ | `acmt.006.001.05` | Account Management Status Report | 52 | 0 | 3 |
| ✅ | `acmt.006.001.06` | Account Management Status Report | 185 | 9 | 21 |
| ✅ | `acmt.006.001.07` **latest** | Account Management Status Report | 185 | 9 | 21 |
| ✅ | `acmt.007.001.01` | Account Opening Request | 429 | 1 | 15 |
| ✅ | `acmt.007.001.02` | Account Opening Request | 563 | 1 | 23 |
| ✅ | `acmt.007.001.03` | Account Opening Request | 799 | 1 | 38 |
| ✅ | `acmt.007.001.04` | Account Opening Request | 799 | 2 | 38 |
| ✅ | `acmt.007.001.05` **latest** | Account Opening Request | 842 | 2 | 38 |
| ✅ | `acmt.008.001.01` | Account Opening Amendment Request | 428 | 1 | 15 |
| ✅ | `acmt.008.001.02` | Account Opening Amendment Request | 563 | 1 | 23 |
| ✅ | `acmt.008.001.03` | Account Opening Amendment Request | 799 | 1 | 38 |
| ✅ | `acmt.008.001.04` | Account Opening Amendment Request | 799 | 2 | 38 |
| ✅ | `acmt.008.001.05` **latest** | Account Opening Amendment Request | 842 | 2 | 38 |
| ✅ | `acmt.009.001.01` | Account Opening Additional Information Request | 161 | 0 | 6 |
| ✅ | `acmt.009.001.02` | Account Opening Additional Information Request | 185 | 0 | 10 |
| ✅ | `acmt.009.001.03` | Account Opening Additional Information Request | 232 | 0 | 13 |
| ✅ | `acmt.009.001.04` **latest** | Account Opening Additional Information Request | 241 | 0 | 13 |
| ✅ | `acmt.010.001.01` | Account Request Acknowledgement | 129 | 0 | 6 |
| ✅ | `acmt.010.001.02` | Account Request Acknowledgement | 140 | 0 | 8 |
| ✅ | `acmt.010.001.03` | Account Request Acknowledgement | 187 | 0 | 11 |
| ✅ | `acmt.010.001.04` **latest** | Account Request Acknowledgement | 196 | 0 | 11 |
| ✅ | `acmt.011.001.01` | Account Request Rejection | 131 | 0 | 6 |
| ✅ | `acmt.011.001.02` | Account Request Rejection | 142 | 0 | 8 |
| ✅ | `acmt.011.001.03` | Account Request Rejection | 189 | 0 | 11 |
| ✅ | `acmt.011.001.04` **latest** | Account Request Rejection | 198 | 0 | 11 |
| ✅ | `acmt.012.001.01` | Account Additional Information Request | 131 | 0 | 5 |
| ✅ | `acmt.012.001.02` | Account Additional Information Request | 142 | 0 | 7 |
| ✅ | `acmt.012.001.03` | Account Additional Information Request | 189 | 0 | 10 |
| ✅ | `acmt.012.001.04` **latest** | Account Additional Information Request | 198 | 0 | 10 |
| ✅ | `acmt.013.001.01` | Account Report Request | 127 | 0 | 5 |
| ✅ | `acmt.013.001.02` | Account Report Request | 135 | 0 | 7 |
| ✅ | `acmt.013.001.03` | Account Report Request | 182 | 0 | 10 |
| ✅ | `acmt.013.001.04` **latest** | Account Report Request | 191 | 0 | 10 |
| ✅ | `acmt.014.001.01` | Account Report | 491 | 1 | 20 |
| ✅ | `acmt.014.001.02` | Account Report | 627 | 1 | 28 |
| ✅ | `acmt.014.001.03` | Account Report | 889 | 1 | 45 |
| ✅ | `acmt.014.001.04` | Account Report | 889 | 2 | 45 |
| ✅ | `acmt.014.001.05` **latest** | Account Report | 936 | 2 | 45 |
| ✅ | `acmt.015.001.01` | Account Excluded Mandate Maintenance Request | 336 | 0 | 10 |
| ✅ | `acmt.015.001.02` | Account Excluded Mandate Maintenance Request | 453 | 0 | 16 |
| ✅ | `acmt.015.001.03` | Account Excluded Mandate Maintenance Request | 643 | 0 | 28 |
| ✅ | `acmt.015.001.04` | Account Excluded Mandate Maintenance Request | 675 | 0 | 28 |
| ✅ | `acmt.015.001.05` **latest** | Account Excluded Mandate Maintenance Request | 674 | 0 | 28 |
| ✅ | `acmt.016.001.01` | Account Excluded Mandate Maintenance Amendment Request | 334 | 0 | 10 |
| ✅ | `acmt.016.001.02` | Account Excluded Mandate Maintenance Amendment Request | 451 | 0 | 16 |
| ✅ | `acmt.016.001.03` | Account Excluded Mandate Maintenance Amendment Request | 641 | 0 | 28 |
| ✅ | `acmt.016.001.04` | Account Excluded Mandate Maintenance Amendment Request | 673 | 0 | 28 |
| ✅ | `acmt.016.001.05` **latest** | Account Excluded Mandate Maintenance Amendment Request | 672 | 0 | 28 |
| ✅ | `acmt.017.001.01` | Account Mandate Maintenance Request | 212 | 1 | 8 |
| ✅ | `acmt.017.001.02` | Account Mandate Maintenance Request | 294 | 1 | 14 |
| ✅ | `acmt.017.001.03` | Account Mandate Maintenance Request | 381 | 1 | 19 |
| ✅ | `acmt.017.001.04` | Account Mandate Maintenance Request | 401 | 1 | 19 |
| ✅ | `acmt.017.001.05` **latest** | Account Mandate Maintenance Request | 400 | 1 | 19 |
| ✅ | `acmt.018.001.01` | Account Mandate Maintenance Amendment Request | 209 | 1 | 8 |
| ✅ | `acmt.018.001.02` | Account Mandate Maintenance Amendment Request | 289 | 1 | 13 |
| ✅ | `acmt.018.001.03` | Account Mandate Maintenance Amendment Request | 376 | 1 | 18 |
| ✅ | `acmt.018.001.04` | Account Mandate Maintenance Amendment Request | 396 | 1 | 18 |
| ✅ | `acmt.018.001.05` **latest** | Account Mandate Maintenance Amendment Request | 395 | 1 | 18 |
| ✅ | `acmt.019.001.01` | Account Closing Request | 181 | 0 | 7 |
| ✅ | `acmt.019.001.02` | Account Closing Request | 195 | 0 | 10 |
| ✅ | `acmt.019.001.03` | Account Closing Request | 268 | 0 | 15 |
| ✅ | `acmt.019.001.04` **latest** | Account Closing Request | 281 | 0 | 15 |
| ✅ | `acmt.020.001.01` | Account Closing Amendment Request | 181 | 0 | 7 |
| ✅ | `acmt.020.001.02` | Account Closing Amendment Request | 192 | 0 | 9 |
| ✅ | `acmt.020.001.03` | Account Closing Amendment Request | 265 | 0 | 14 |
| ✅ | `acmt.020.001.04` **latest** | Account Closing Amendment Request | 278 | 0 | 14 |
| ✅ | `acmt.021.001.01` | Account Closing Additional Information Request | 185 | 0 | 7 |
| ✅ | `acmt.021.001.02` | Account Closing Additional Information Request | 196 | 0 | 9 |
| ✅ | `acmt.021.001.03` | Account Closing Additional Information Request | 269 | 0 | 14 |
| ✅ | `acmt.021.001.04` **latest** | Account Closing Additional Information Request | 282 | 0 | 14 |
| ✅ | `acmt.022.001.01` | Identification Modification Advice | 464 | 0 | 17 |
| ✅ | `acmt.022.001.02` | Identification Modification Advice | 549 | 0 | 20 |
| ✅ | `acmt.022.001.03` | Identification Modification Advice | 857 | 2 | 43 |
| ✅ | `acmt.022.001.04` **latest** | Identification Modification Advice | 916 | 2 | 43 |
| ✅ | `acmt.023.001.01` | Identification Verification Request | 360 | 0 | 13 |
| ✅ | `acmt.023.001.02` | Identification Verification Request | 404 | 0 | 15 |
| ✅ | `acmt.023.001.03` | Identification Verification Request | 627 | 1 | 31 |
| ✅ | `acmt.023.001.04` **latest** | Identification Verification Request | 673 | 1 | 31 |
| ✅ | `acmt.024.001.01` | Identification Verification Report | 461 | 0 | 18 |
| ✅ | `acmt.024.001.02` | Identification Verification Report | 546 | 0 | 21 |
| ✅ | `acmt.024.001.03` | Identification Verification Report | 854 | 2 | 44 |
| ✅ | `acmt.024.001.04` **latest** | Identification Verification Report | 913 | 2 | 44 |
| ✅ | `acmt.027.001.01` | Account Switch Information Request | 1,744 | 2 | 76 |
| ✅ | `acmt.027.001.02` | Account Switch Information Request | 2,912 | 2 | 144 |
| ✅ | `acmt.027.001.03` | Account Switch Information Request | 2,912 | 2 | 144 |
| ✅ | `acmt.027.001.04` | Account Switch Information Request | 2,912 | 6 | 144 |
| ✅ | `acmt.027.001.05` | Account Switch Information Request | 3,060 | 12 | 142 |
| ✅ | `acmt.027.001.06` **latest** | Account Switch Information Request | 3,078 | 14 | 144 |
| ✅ | `acmt.028.001.01` | Account Switch Information Response | 1,151 | 15 | 56 |
| ✅ | `acmt.028.001.02` | Account Switch Information Response | 1,856 | 15 | 101 |
| ✅ | `acmt.028.001.03` | Account Switch Information Response | 1,856 | 15 | 101 |
| ✅ | `acmt.028.001.04` | Account Switch Information Response | 1,856 | 21 | 101 |
| ✅ | `acmt.028.001.05` | Account Switch Information Response | 1,941 | 21 | 100 |
| ✅ | `acmt.028.001.06` **latest** | Account Switch Information Response | 1,950 | 22 | 101 |
| ✅ | `acmt.029.001.01` | Account Switch Cancel Existing Payment | 1,049 | 15 | 51 |
| ✅ | `acmt.029.001.02` | Account Switch Cancel Existing Payment | 1,702 | 15 | 92 |
| ✅ | `acmt.029.001.03` | Account Switch Cancel Existing Payment | 1,702 | 15 | 92 |
| ✅ | `acmt.029.001.04` | Account Switch Cancel Existing Payment | 1,702 | 20 | 92 |
| ✅ | `acmt.029.001.05` | Account Switch Cancel Existing Payment | 1,778 | 20 | 91 |
| ✅ | `acmt.029.001.06` **latest** | Account Switch Cancel Existing Payment | 1,787 | 21 | 92 |
| ✅ | `acmt.030.001.01` | Account Switch Request Redirection | 225 | 0 | 12 |
| ✅ | `acmt.030.001.02` | Account Switch Request Redirection | 329 | 0 | 20 |
| ✅ | `acmt.030.001.03` | Account Switch Request Redirection | 329 | 2 | 20 |
| ✅ | `acmt.030.001.04` **latest** | Account Switch Request Redirection | 347 | 2 | 20 |
| ✅ | `acmt.031.001.01` | Account Switch Request Balance Transfer | 1,438 | 2 | 64 |
| ✅ | `acmt.031.001.02` | Account Switch Request Balance Transfer | 2,484 | 2 | 126 |
| ✅ | `acmt.031.001.03` | Account Switch Request Balance Transfer | 2,484 | 2 | 126 |
| ✅ | `acmt.031.001.04` | Account Switch Request Balance Transfer | 2,484 | 6 | 126 |
| ✅ | `acmt.031.001.05` | Account Switch Request Balance Transfer | 2,604 | 12 | 124 |
| ✅ | `acmt.031.001.06` **latest** | Account Switch Request Balance Transfer | 2,622 | 14 | 126 |
| ✅ | `acmt.032.001.01` | Account Switch Balance Transfer Acknowledgement | 1,342 | 2 | 59 |
| ✅ | `acmt.032.001.02` | Account Switch Balance Transfer Acknowledgement | 2,336 | 2 | 117 |
| ✅ | `acmt.032.001.03` | Account Switch Balance Transfer Acknowledgement | 2,336 | 2 | 117 |
| ✅ | `acmt.032.001.04` | Account Switch Balance Transfer Acknowledgement | 2,336 | 5 | 117 |
| ✅ | `acmt.032.001.05` | Account Switch Balance Transfer Acknowledgement | 2,447 | 11 | 115 |
| ✅ | `acmt.032.001.06` **latest** | Account Switch Balance Transfer Acknowledgement | 2,465 | 13 | 117 |
| ✅ | `acmt.033.001.01` | Account Switch Notify Account Switch Complete | 21 | 0 | 2 |
| ✅ | `acmt.033.001.02` **latest** | Account Switch Notify Account Switch Complete | 21 | 0 | 2 |
| ✅ | `acmt.034.001.01` | Account Switch Request Payment | 734 | 4 | 33 |
| ✅ | `acmt.034.001.02` | Account Switch Request Payment | 1,257 | 4 | 64 |
| ✅ | `acmt.034.001.03` | Account Switch Request Payment | 1,257 | 4 | 64 |
| ✅ | `acmt.034.001.04` | Account Switch Request Payment | 1,257 | 6 | 64 |
| ✅ | `acmt.034.001.05` | Account Switch Request Payment | 1,310 | 6 | 63 |
| ✅ | `acmt.034.001.06` **latest** | Account Switch Request Payment | 1,319 | 7 | 64 |
| ✅ | `acmt.035.001.01` | Account Switch Payment Response | 21 | 0 | 2 |
| ✅ | `acmt.035.001.02` **latest** | Account Switch Payment Response | 21 | 0 | 2 |
| ✅ | `acmt.036.001.01` **latest** | Account Switch Termination Switch | 21 | 0 | 2 |
| ✅ | `acmt.037.001.01` | Account Switch Technical Rejection | 21 | 0 | 2 |
| ✅ | `acmt.037.001.02` **latest** | Account Switch Technical Rejection | 21 | 0 | 2 |

[All areas](../MessageCoverage.md)
