# acmt: Account Management

158 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `acmt.001.001.02` | Account Opening Instruction | 4,685 | 31 | 7 | 83 |
| ✅ | `acmt.001.001.03` | Account Opening Instruction | 5,842 | 51 | 8 | 194 |
| ✅ | `acmt.001.001.04` | Account Opening Instruction | 6,085 | 59 | 6 | 226 |
| ✅ | `acmt.001.001.05` | Account Opening Instruction | 6,740 | 59 | 6 | 286 |
| ✅ | `acmt.001.001.06` | Account Opening Instruction | 9,334 | 54 | 6 | 435 |
| ✅ | `acmt.001.001.07` | Account Opening Instruction | 12,135 | 73 | 6 | 621 |
| ✅ | `acmt.001.001.08` **latest** | Account Opening Instruction | 12,467 | 89 | 6 | 653 |
| ✅ | `acmt.002.001.02` | Account Details Confirmation | 4,748 | 31 | 7 | 86 |
| ✅ | `acmt.002.001.03` | Account Details Confirmation | 5,905 | 51 | 8 | 197 |
| ✅ | `acmt.002.001.04` | Account Details Confirmation | 6,148 | 59 | 6 | 229 |
| ✅ | `acmt.002.001.05` | Account Details Confirmation | 6,762 | 59 | 6 | 285 |
| ✅ | `acmt.002.001.06` | Account Details Confirmation | 9,346 | 54 | 6 | 436 |
| ✅ | `acmt.002.001.07` | Account Details Confirmation | 12,235 | 82 | 6 | 635 |
| ✅ | `acmt.002.001.08` **latest** | Account Details Confirmation | 12,567 | 98 | 6 | 667 |
| ✅ | `acmt.003.001.02` | Account Modification Instruction | 4,947 | 29 | 9 | 162 |
| ✅ | `acmt.003.001.03` | Account Modification Instruction | 6,032 | 50 | 9 | 218 |
| ✅ | `acmt.003.001.04` | Account Modification Instruction | 6,390 | 57 | 8 | 306 |
| ✅ | `acmt.003.001.05` | Account Modification Instruction | 6,990 | 58 | 7 | 366 |
| ✅ | `acmt.003.001.06` | Account Modification Instruction | 9,630 | 53 | 8 | 505 |
| ✅ | `acmt.003.001.07` | Account Modification Instruction | 12,464 | 75 | 8 | 702 |
| ✅ | `acmt.003.001.08` **latest** | Account Modification Instruction | 12,795 | 91 | 8 | 734 |
| ✅ | `acmt.005.001.02` | Request For Account Management Status Report | 110 | 1 | 2 | 2 |
| ✅ | `acmt.005.001.03` | Request For Account Management Status Report | 118 | 1 | 2 | 2 |
| ✅ | `acmt.005.001.04` | Request For Account Management Status Report | 117 | 1 | 2 | 2 |
| ✅ | `acmt.005.001.05` | Request For Account Management Status Report | 122 | 1 | 0 | 2 |
| ✅ | `acmt.005.001.06` **latest** | Request For Account Management Status Report | 123 | 1 | 0 | 2 |
| ✅ | `acmt.006.001.02` | Account Management Status Report | 36 | 0 | 0 | 2 |
| ✅ | `acmt.006.001.03` | Account Management Status Report | 42 | 0 | 0 | 2 |
| ✅ | `acmt.006.001.04` | Account Management Status Report | 51 | 0 | 1 | 2 |
| ✅ | `acmt.006.001.05` | Account Management Status Report | 52 | 0 | 1 | 2 |
| ✅ | `acmt.006.001.06` | Account Management Status Report | 185 | 9 | 1 | 20 |
| ✅ | `acmt.006.001.07` **latest** | Account Management Status Report | 185 | 9 | 1 | 20 |
| ✅ | `acmt.007.001.01` | Account Opening Request | 429 | 1 | 1 | 14 |
| ✅ | `acmt.007.001.02` | Account Opening Request | 563 | 1 | 2 | 21 |
| ✅ | `acmt.007.001.03` | Account Opening Request | 799 | 1 | 2 | 36 |
| ✅ | `acmt.007.001.04` | Account Opening Request | 799 | 2 | 3 | 36 |
| ✅ | `acmt.007.001.05` **latest** | Account Opening Request | 842 | 2 | 3 | 36 |
| ✅ | `acmt.008.001.01` | Account Opening Amendment Request | 428 | 1 | 1 | 14 |
| ✅ | `acmt.008.001.02` | Account Opening Amendment Request | 563 | 1 | 2 | 21 |
| ✅ | `acmt.008.001.03` | Account Opening Amendment Request | 799 | 1 | 2 | 36 |
| ✅ | `acmt.008.001.04` | Account Opening Amendment Request | 799 | 2 | 3 | 36 |
| ✅ | `acmt.008.001.05` **latest** | Account Opening Amendment Request | 842 | 2 | 3 | 36 |
| ✅ | `acmt.009.001.01` | Account Opening Additional Information Request | 161 | 0 | 0 | 6 |
| ✅ | `acmt.009.001.02` | Account Opening Additional Information Request | 185 | 0 | 1 | 9 |
| ✅ | `acmt.009.001.03` | Account Opening Additional Information Request | 232 | 0 | 1 | 12 |
| ✅ | `acmt.009.001.04` **latest** | Account Opening Additional Information Request | 241 | 0 | 1 | 12 |
| ✅ | `acmt.010.001.01` | Account Request Acknowledgement | 129 | 0 | 0 | 6 |
| ✅ | `acmt.010.001.02` | Account Request Acknowledgement | 140 | 0 | 1 | 7 |
| ✅ | `acmt.010.001.03` | Account Request Acknowledgement | 187 | 0 | 1 | 10 |
| ✅ | `acmt.010.001.04` **latest** | Account Request Acknowledgement | 196 | 0 | 1 | 10 |
| ✅ | `acmt.011.001.01` | Account Request Rejection | 131 | 0 | 0 | 6 |
| ✅ | `acmt.011.001.02` | Account Request Rejection | 142 | 0 | 1 | 7 |
| ✅ | `acmt.011.001.03` | Account Request Rejection | 189 | 0 | 1 | 10 |
| ✅ | `acmt.011.001.04` **latest** | Account Request Rejection | 198 | 0 | 1 | 10 |
| ✅ | `acmt.012.001.01` | Account Additional Information Request | 131 | 0 | 0 | 5 |
| ✅ | `acmt.012.001.02` | Account Additional Information Request | 142 | 0 | 1 | 6 |
| ✅ | `acmt.012.001.03` | Account Additional Information Request | 189 | 0 | 1 | 9 |
| ✅ | `acmt.012.001.04` **latest** | Account Additional Information Request | 198 | 0 | 1 | 9 |
| ✅ | `acmt.013.001.01` | Account Report Request | 127 | 0 | 0 | 5 |
| ✅ | `acmt.013.001.02` | Account Report Request | 135 | 0 | 1 | 6 |
| ✅ | `acmt.013.001.03` | Account Report Request | 182 | 0 | 1 | 9 |
| ✅ | `acmt.013.001.04` **latest** | Account Report Request | 191 | 0 | 1 | 9 |
| ✅ | `acmt.014.001.01` | Account Report | 491 | 1 | 3 | 17 |
| ✅ | `acmt.014.001.02` | Account Report | 627 | 1 | 4 | 24 |
| ✅ | `acmt.014.001.03` | Account Report | 889 | 1 | 4 | 41 |
| ✅ | `acmt.014.001.04` | Account Report | 889 | 2 | 5 | 41 |
| ✅ | `acmt.014.001.05` **latest** | Account Report | 936 | 2 | 5 | 41 |
| ✅ | `acmt.015.001.01` | Account Excluded Mandate Maintenance Request | 336 | 0 | 0 | 10 |
| ✅ | `acmt.015.001.02` | Account Excluded Mandate Maintenance Request | 453 | 0 | 1 | 15 |
| ✅ | `acmt.015.001.03` | Account Excluded Mandate Maintenance Request | 643 | 0 | 1 | 27 |
| ✅ | `acmt.015.001.04` | Account Excluded Mandate Maintenance Request | 675 | 0 | 1 | 27 |
| ✅ | `acmt.015.001.05` **latest** | Account Excluded Mandate Maintenance Request | 674 | 0 | 1 | 27 |
| ✅ | `acmt.016.001.01` | Account Excluded Mandate Maintenance Amendment Request | 334 | 0 | 0 | 10 |
| ✅ | `acmt.016.001.02` | Account Excluded Mandate Maintenance Amendment Request | 451 | 0 | 1 | 15 |
| ✅ | `acmt.016.001.03` | Account Excluded Mandate Maintenance Amendment Request | 641 | 0 | 1 | 27 |
| ✅ | `acmt.016.001.04` | Account Excluded Mandate Maintenance Amendment Request | 673 | 0 | 1 | 27 |
| ✅ | `acmt.016.001.05` **latest** | Account Excluded Mandate Maintenance Amendment Request | 672 | 0 | 1 | 27 |
| ✅ | `acmt.017.001.01` | Account Mandate Maintenance Request | 212 | 1 | 1 | 7 |
| ✅ | `acmt.017.001.02` | Account Mandate Maintenance Request | 294 | 1 | 3 | 11 |
| ✅ | `acmt.017.001.03` | Account Mandate Maintenance Request | 381 | 1 | 3 | 16 |
| ✅ | `acmt.017.001.04` | Account Mandate Maintenance Request | 401 | 1 | 3 | 16 |
| ✅ | `acmt.017.001.05` **latest** | Account Mandate Maintenance Request | 400 | 1 | 3 | 16 |
| ✅ | `acmt.018.001.01` | Account Mandate Maintenance Amendment Request | 209 | 1 | 1 | 7 |
| ✅ | `acmt.018.001.02` | Account Mandate Maintenance Amendment Request | 289 | 1 | 2 | 11 |
| ✅ | `acmt.018.001.03` | Account Mandate Maintenance Amendment Request | 376 | 1 | 2 | 16 |
| ✅ | `acmt.018.001.04` | Account Mandate Maintenance Amendment Request | 396 | 1 | 2 | 16 |
| ✅ | `acmt.018.001.05` **latest** | Account Mandate Maintenance Amendment Request | 395 | 1 | 2 | 16 |
| ✅ | `acmt.019.001.01` | Account Closing Request | 181 | 0 | 0 | 7 |
| ✅ | `acmt.019.001.02` | Account Closing Request | 195 | 0 | 2 | 8 |
| ✅ | `acmt.019.001.03` | Account Closing Request | 268 | 0 | 2 | 13 |
| ✅ | `acmt.019.001.04` **latest** | Account Closing Request | 281 | 0 | 2 | 13 |
| ✅ | `acmt.020.001.01` | Account Closing Amendment Request | 181 | 0 | 0 | 7 |
| ✅ | `acmt.020.001.02` | Account Closing Amendment Request | 192 | 0 | 1 | 8 |
| ✅ | `acmt.020.001.03` | Account Closing Amendment Request | 265 | 0 | 1 | 13 |
| ✅ | `acmt.020.001.04` **latest** | Account Closing Amendment Request | 278 | 0 | 1 | 13 |
| ✅ | `acmt.021.001.01` | Account Closing Additional Information Request | 185 | 0 | 0 | 7 |
| ✅ | `acmt.021.001.02` | Account Closing Additional Information Request | 196 | 0 | 1 | 8 |
| ✅ | `acmt.021.001.03` | Account Closing Additional Information Request | 269 | 0 | 1 | 13 |
| ✅ | `acmt.021.001.04` **latest** | Account Closing Additional Information Request | 282 | 0 | 1 | 13 |
| ✅ | `acmt.022.001.01` | Identification Modification Advice | 464 | 0 | 0 | 17 |
| ✅ | `acmt.022.001.02` | Identification Modification Advice | 549 | 0 | 1 | 19 |
| ✅ | `acmt.022.001.03` | Identification Modification Advice | 857 | 2 | 3 | 42 |
| ✅ | `acmt.022.001.04` **latest** | Identification Modification Advice | 916 | 2 | 3 | 42 |
| ✅ | `acmt.023.001.01` | Identification Verification Request | 360 | 0 | 0 | 13 |
| ✅ | `acmt.023.001.02` | Identification Verification Request | 404 | 0 | 1 | 14 |
| ✅ | `acmt.023.001.03` | Identification Verification Request | 627 | 1 | 2 | 30 |
| ✅ | `acmt.023.001.04` **latest** | Identification Verification Request | 673 | 1 | 2 | 30 |
| ✅ | `acmt.024.001.01` | Identification Verification Report | 461 | 0 | 0 | 18 |
| ✅ | `acmt.024.001.02` | Identification Verification Report | 546 | 0 | 1 | 20 |
| ✅ | `acmt.024.001.03` | Identification Verification Report | 854 | 2 | 3 | 43 |
| ✅ | `acmt.024.001.04` **latest** | Identification Verification Report | 913 | 2 | 3 | 43 |
| ✅ | `acmt.027.001.01` | Account Switch Information Request | 1,744 | 2 | 1 | 75 |
| ✅ | `acmt.027.001.02` | Account Switch Information Request | 2,912 | 2 | 1 | 143 |
| ✅ | `acmt.027.001.03` | Account Switch Information Request | 2,912 | 2 | 1 | 143 |
| ✅ | `acmt.027.001.04` | Account Switch Information Request | 2,912 | 6 | 5 | 143 |
| ✅ | `acmt.027.001.05` | Account Switch Information Request | 3,060 | 12 | 13 | 141 |
| ✅ | `acmt.027.001.06` **latest** | Account Switch Information Request | 3,078 | 14 | 13 | 143 |
| ✅ | `acmt.028.001.01` | Account Switch Information Response | 1,151 | 15 | 8 | 55 |
| ✅ | `acmt.028.001.02` | Account Switch Information Response | 1,856 | 15 | 8 | 100 |
| ✅ | `acmt.028.001.03` | Account Switch Information Response | 1,856 | 15 | 8 | 100 |
| ✅ | `acmt.028.001.04` | Account Switch Information Response | 1,856 | 21 | 14 | 100 |
| ✅ | `acmt.028.001.05` | Account Switch Information Response | 1,941 | 21 | 16 | 99 |
| ✅ | `acmt.028.001.06` **latest** | Account Switch Information Response | 1,950 | 22 | 16 | 100 |
| ✅ | `acmt.029.001.01` | Account Switch Cancel Existing Payment | 1,049 | 15 | 8 | 50 |
| ✅ | `acmt.029.001.02` | Account Switch Cancel Existing Payment | 1,702 | 15 | 8 | 91 |
| ✅ | `acmt.029.001.03` | Account Switch Cancel Existing Payment | 1,702 | 15 | 8 | 91 |
| ✅ | `acmt.029.001.04` | Account Switch Cancel Existing Payment | 1,702 | 20 | 13 | 91 |
| ✅ | `acmt.029.001.05` | Account Switch Cancel Existing Payment | 1,778 | 20 | 15 | 90 |
| ✅ | `acmt.029.001.06` **latest** | Account Switch Cancel Existing Payment | 1,787 | 21 | 15 | 91 |
| ✅ | `acmt.030.001.01` | Account Switch Request Redirection | 225 | 0 | 1 | 11 |
| ✅ | `acmt.030.001.02` | Account Switch Request Redirection | 329 | 0 | 1 | 19 |
| ✅ | `acmt.030.001.03` | Account Switch Request Redirection | 329 | 2 | 3 | 19 |
| ✅ | `acmt.030.001.04` **latest** | Account Switch Request Redirection | 347 | 2 | 3 | 19 |
| ✅ | `acmt.031.001.01` | Account Switch Request Balance Transfer | 1,438 | 2 | 1 | 63 |
| ✅ | `acmt.031.001.02` | Account Switch Request Balance Transfer | 2,484 | 2 | 1 | 125 |
| ✅ | `acmt.031.001.03` | Account Switch Request Balance Transfer | 2,484 | 2 | 1 | 125 |
| ✅ | `acmt.031.001.04` | Account Switch Request Balance Transfer | 2,484 | 6 | 5 | 125 |
| ✅ | `acmt.031.001.05` | Account Switch Request Balance Transfer | 2,604 | 12 | 13 | 123 |
| ✅ | `acmt.031.001.06` **latest** | Account Switch Request Balance Transfer | 2,622 | 14 | 13 | 125 |
| ✅ | `acmt.032.001.01` | Account Switch Balance Transfer Acknowledgement | 1,342 | 2 | 1 | 58 |
| ✅ | `acmt.032.001.02` | Account Switch Balance Transfer Acknowledgement | 2,336 | 2 | 1 | 116 |
| ✅ | `acmt.032.001.03` | Account Switch Balance Transfer Acknowledgement | 2,336 | 2 | 1 | 116 |
| ✅ | `acmt.032.001.04` | Account Switch Balance Transfer Acknowledgement | 2,336 | 5 | 4 | 116 |
| ✅ | `acmt.032.001.05` | Account Switch Balance Transfer Acknowledgement | 2,447 | 11 | 12 | 114 |
| ✅ | `acmt.032.001.06` **latest** | Account Switch Balance Transfer Acknowledgement | 2,465 | 13 | 12 | 116 |
| ✅ | `acmt.033.001.01` | Account Switch Notify Account Switch Complete | 21 | 0 | 1 | 1 |
| ✅ | `acmt.033.001.02` **latest** | Account Switch Notify Account Switch Complete | 21 | 0 | 1 | 1 |
| ✅ | `acmt.034.001.01` | Account Switch Request Payment | 734 | 4 | 3 | 32 |
| ✅ | `acmt.034.001.02` | Account Switch Request Payment | 1,257 | 4 | 3 | 63 |
| ✅ | `acmt.034.001.03` | Account Switch Request Payment | 1,257 | 4 | 3 | 63 |
| ✅ | `acmt.034.001.04` | Account Switch Request Payment | 1,257 | 6 | 5 | 63 |
| ✅ | `acmt.034.001.05` | Account Switch Request Payment | 1,310 | 6 | 7 | 62 |
| ✅ | `acmt.034.001.06` **latest** | Account Switch Request Payment | 1,319 | 7 | 7 | 63 |
| ✅ | `acmt.035.001.01` | Account Switch Payment Response | 21 | 0 | 1 | 1 |
| ✅ | `acmt.035.001.02` **latest** | Account Switch Payment Response | 21 | 0 | 1 | 1 |
| ✅ | `acmt.036.001.01` **latest** | Account Switch Termination Switch | 21 | 0 | 1 | 1 |
| ✅ | `acmt.037.001.01` | Account Switch Technical Rejection | 21 | 0 | 1 | 1 |
| ✅ | `acmt.037.001.02` **latest** | Account Switch Technical Rejection | 21 | 0 | 1 | 1 |

[All areas](../MessageCoverage.md)
