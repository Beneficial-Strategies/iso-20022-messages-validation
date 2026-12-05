# acmt: Account Management

158 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `acmt.001.001.02` | Account Opening Instruction | 4,768 | 31 | 7 | 0 |
| ✅ | `acmt.001.001.03` | Account Opening Instruction | 6,036 | 51 | 8 | 0 |
| ✅ | `acmt.001.001.04` | Account Opening Instruction | 6,311 | 59 | 6 | 0 |
| ✅ | `acmt.001.001.05` | Account Opening Instruction | 7,026 | 59 | 6 | 0 |
| ✅ | `acmt.001.001.06` | Account Opening Instruction | 9,769 | 54 | 6 | 0 |
| ✅ | `acmt.001.001.07` | Account Opening Instruction | 12,756 | 73 | 6 | 0 |
| ✅ | `acmt.001.001.08` **latest** | Account Opening Instruction | 13,120 | 89 | 6 | 0 |
| ✅ | `acmt.002.001.02` | Account Details Confirmation | 4,834 | 31 | 7 | 0 |
| ✅ | `acmt.002.001.03` | Account Details Confirmation | 6,102 | 51 | 8 | 0 |
| ✅ | `acmt.002.001.04` | Account Details Confirmation | 6,377 | 59 | 6 | 0 |
| ✅ | `acmt.002.001.05` | Account Details Confirmation | 7,047 | 59 | 6 | 0 |
| ✅ | `acmt.002.001.06` | Account Details Confirmation | 9,782 | 54 | 6 | 0 |
| ✅ | `acmt.002.001.07` | Account Details Confirmation | 12,870 | 82 | 6 | 0 |
| ✅ | `acmt.002.001.08` **latest** | Account Details Confirmation | 13,234 | 98 | 6 | 0 |
| ✅ | `acmt.003.001.02` | Account Modification Instruction | 5,109 | 29 | 9 | 0 |
| ✅ | `acmt.003.001.03` | Account Modification Instruction | 6,250 | 50 | 9 | 0 |
| ✅ | `acmt.003.001.04` | Account Modification Instruction | 6,696 | 57 | 8 | 0 |
| ✅ | `acmt.003.001.05` | Account Modification Instruction | 7,356 | 58 | 7 | 0 |
| ✅ | `acmt.003.001.06` | Account Modification Instruction | 10,135 | 53 | 8 | 0 |
| ✅ | `acmt.003.001.07` | Account Modification Instruction | 13,166 | 75 | 8 | 0 |
| ✅ | `acmt.003.001.08` **latest** | Account Modification Instruction | 13,529 | 91 | 8 | 0 |
| ✅ | `acmt.005.001.02` | Request For Account Management Status Report | 112 | 1 | 2 | 0 |
| ✅ | `acmt.005.001.03` | Request For Account Management Status Report | 120 | 1 | 2 | 0 |
| ✅ | `acmt.005.001.04` | Request For Account Management Status Report | 119 | 1 | 2 | 0 |
| ✅ | `acmt.005.001.05` | Request For Account Management Status Report | 124 | 1 | 0 | 0 |
| ✅ | `acmt.005.001.06` **latest** | Request For Account Management Status Report | 125 | 1 | 0 | 0 |
| ✅ | `acmt.006.001.02` | Account Management Status Report | 38 | 0 | 0 | 0 |
| ✅ | `acmt.006.001.03` | Account Management Status Report | 44 | 0 | 0 | 0 |
| ✅ | `acmt.006.001.04` | Account Management Status Report | 53 | 0 | 1 | 0 |
| ✅ | `acmt.006.001.05` | Account Management Status Report | 54 | 0 | 1 | 0 |
| ✅ | `acmt.006.001.06` | Account Management Status Report | 205 | 9 | 1 | 0 |
| ✅ | `acmt.006.001.07` **latest** | Account Management Status Report | 205 | 9 | 1 | 0 |
| ✅ | `acmt.007.001.01` | Account Opening Request | 443 | 1 | 1 | 0 |
| ✅ | `acmt.007.001.02` | Account Opening Request | 584 | 1 | 2 | 0 |
| ✅ | `acmt.007.001.03` | Account Opening Request | 835 | 1 | 2 | 0 |
| ✅ | `acmt.007.001.04` | Account Opening Request | 835 | 2 | 3 | 0 |
| ✅ | `acmt.007.001.05` **latest** | Account Opening Request | 878 | 2 | 3 | 0 |
| ✅ | `acmt.008.001.01` | Account Opening Amendment Request | 442 | 1 | 1 | 0 |
| ✅ | `acmt.008.001.02` | Account Opening Amendment Request | 584 | 1 | 2 | 0 |
| ✅ | `acmt.008.001.03` | Account Opening Amendment Request | 835 | 1 | 2 | 0 |
| ✅ | `acmt.008.001.04` | Account Opening Amendment Request | 835 | 2 | 3 | 0 |
| ✅ | `acmt.008.001.05` **latest** | Account Opening Amendment Request | 878 | 2 | 3 | 0 |
| ✅ | `acmt.009.001.01` | Account Opening Additional Information Request | 167 | 0 | 0 | 0 |
| ✅ | `acmt.009.001.02` | Account Opening Additional Information Request | 194 | 0 | 1 | 0 |
| ✅ | `acmt.009.001.03` | Account Opening Additional Information Request | 244 | 0 | 1 | 0 |
| ✅ | `acmt.009.001.04` **latest** | Account Opening Additional Information Request | 253 | 0 | 1 | 0 |
| ✅ | `acmt.010.001.01` | Account Request Acknowledgement | 135 | 0 | 0 | 0 |
| ✅ | `acmt.010.001.02` | Account Request Acknowledgement | 147 | 0 | 1 | 0 |
| ✅ | `acmt.010.001.03` | Account Request Acknowledgement | 197 | 0 | 1 | 0 |
| ✅ | `acmt.010.001.04` **latest** | Account Request Acknowledgement | 206 | 0 | 1 | 0 |
| ✅ | `acmt.011.001.01` | Account Request Rejection | 137 | 0 | 0 | 0 |
| ✅ | `acmt.011.001.02` | Account Request Rejection | 149 | 0 | 1 | 0 |
| ✅ | `acmt.011.001.03` | Account Request Rejection | 199 | 0 | 1 | 0 |
| ✅ | `acmt.011.001.04` **latest** | Account Request Rejection | 208 | 0 | 1 | 0 |
| ✅ | `acmt.012.001.01` | Account Additional Information Request | 136 | 0 | 0 | 0 |
| ✅ | `acmt.012.001.02` | Account Additional Information Request | 148 | 0 | 1 | 0 |
| ✅ | `acmt.012.001.03` | Account Additional Information Request | 198 | 0 | 1 | 0 |
| ✅ | `acmt.012.001.04` **latest** | Account Additional Information Request | 207 | 0 | 1 | 0 |
| ✅ | `acmt.013.001.01` | Account Report Request | 132 | 0 | 0 | 0 |
| ✅ | `acmt.013.001.02` | Account Report Request | 141 | 0 | 1 | 0 |
| ✅ | `acmt.013.001.03` | Account Report Request | 191 | 0 | 1 | 0 |
| ✅ | `acmt.013.001.04` **latest** | Account Report Request | 200 | 0 | 1 | 0 |
| ✅ | `acmt.014.001.01` | Account Report | 508 | 1 | 3 | 0 |
| ✅ | `acmt.014.001.02` | Account Report | 651 | 1 | 4 | 0 |
| ✅ | `acmt.014.001.03` | Account Report | 930 | 1 | 4 | 0 |
| ✅ | `acmt.014.001.04` | Account Report | 930 | 2 | 5 | 0 |
| ✅ | `acmt.014.001.05` **latest** | Account Report | 977 | 2 | 5 | 0 |
| ✅ | `acmt.015.001.01` | Account Excluded Mandate Maintenance Request | 346 | 0 | 0 | 0 |
| ✅ | `acmt.015.001.02` | Account Excluded Mandate Maintenance Request | 468 | 0 | 1 | 0 |
| ✅ | `acmt.015.001.03` | Account Excluded Mandate Maintenance Request | 670 | 0 | 1 | 0 |
| ✅ | `acmt.015.001.04` | Account Excluded Mandate Maintenance Request | 702 | 0 | 1 | 0 |
| ✅ | `acmt.015.001.05` **latest** | Account Excluded Mandate Maintenance Request | 701 | 0 | 1 | 0 |
| ✅ | `acmt.016.001.01` | Account Excluded Mandate Maintenance Amendment Request | 344 | 0 | 0 | 0 |
| ✅ | `acmt.016.001.02` | Account Excluded Mandate Maintenance Amendment Request | 466 | 0 | 1 | 0 |
| ✅ | `acmt.016.001.03` | Account Excluded Mandate Maintenance Amendment Request | 668 | 0 | 1 | 0 |
| ✅ | `acmt.016.001.04` | Account Excluded Mandate Maintenance Amendment Request | 700 | 0 | 1 | 0 |
| ✅ | `acmt.016.001.05` **latest** | Account Excluded Mandate Maintenance Amendment Request | 699 | 0 | 1 | 0 |
| ✅ | `acmt.017.001.01` | Account Mandate Maintenance Request | 219 | 1 | 1 | 0 |
| ✅ | `acmt.017.001.02` | Account Mandate Maintenance Request | 305 | 1 | 3 | 0 |
| ✅ | `acmt.017.001.03` | Account Mandate Maintenance Request | 397 | 1 | 3 | 0 |
| ✅ | `acmt.017.001.04` | Account Mandate Maintenance Request | 417 | 1 | 3 | 0 |
| ✅ | `acmt.017.001.05` **latest** | Account Mandate Maintenance Request | 416 | 1 | 3 | 0 |
| ✅ | `acmt.018.001.01` | Account Mandate Maintenance Amendment Request | 216 | 1 | 1 | 0 |
| ✅ | `acmt.018.001.02` | Account Mandate Maintenance Amendment Request | 300 | 1 | 2 | 0 |
| ✅ | `acmt.018.001.03` | Account Mandate Maintenance Amendment Request | 392 | 1 | 2 | 0 |
| ✅ | `acmt.018.001.04` | Account Mandate Maintenance Amendment Request | 412 | 1 | 2 | 0 |
| ✅ | `acmt.018.001.05` **latest** | Account Mandate Maintenance Amendment Request | 411 | 1 | 2 | 0 |
| ✅ | `acmt.019.001.01` | Account Closing Request | 188 | 0 | 0 | 0 |
| ✅ | `acmt.019.001.02` | Account Closing Request | 203 | 0 | 2 | 0 |
| ✅ | `acmt.019.001.03` | Account Closing Request | 281 | 0 | 2 | 0 |
| ✅ | `acmt.019.001.04` **latest** | Account Closing Request | 294 | 0 | 2 | 0 |
| ✅ | `acmt.020.001.01` | Account Closing Amendment Request | 188 | 0 | 0 | 0 |
| ✅ | `acmt.020.001.02` | Account Closing Amendment Request | 200 | 0 | 1 | 0 |
| ✅ | `acmt.020.001.03` | Account Closing Amendment Request | 278 | 0 | 1 | 0 |
| ✅ | `acmt.020.001.04` **latest** | Account Closing Amendment Request | 291 | 0 | 1 | 0 |
| ✅ | `acmt.021.001.01` | Account Closing Additional Information Request | 192 | 0 | 0 | 0 |
| ✅ | `acmt.021.001.02` | Account Closing Additional Information Request | 204 | 0 | 1 | 0 |
| ✅ | `acmt.021.001.03` | Account Closing Additional Information Request | 282 | 0 | 1 | 0 |
| ✅ | `acmt.021.001.04` **latest** | Account Closing Additional Information Request | 295 | 0 | 1 | 0 |
| ✅ | `acmt.022.001.01` | Identification Modification Advice | 481 | 0 | 0 | 0 |
| ✅ | `acmt.022.001.02` | Identification Modification Advice | 568 | 0 | 1 | 0 |
| ✅ | `acmt.022.001.03` | Identification Modification Advice | 899 | 2 | 3 | 0 |
| ✅ | `acmt.022.001.04` **latest** | Identification Modification Advice | 958 | 2 | 3 | 0 |
| ✅ | `acmt.023.001.01` | Identification Verification Request | 373 | 0 | 0 | 0 |
| ✅ | `acmt.023.001.02` | Identification Verification Request | 418 | 0 | 1 | 0 |
| ✅ | `acmt.023.001.03` | Identification Verification Request | 657 | 1 | 2 | 0 |
| ✅ | `acmt.023.001.04` **latest** | Identification Verification Request | 703 | 1 | 2 | 0 |
| ✅ | `acmt.024.001.01` | Identification Verification Report | 479 | 0 | 0 | 0 |
| ✅ | `acmt.024.001.02` | Identification Verification Report | 566 | 0 | 1 | 0 |
| ✅ | `acmt.024.001.03` | Identification Verification Report | 897 | 2 | 3 | 0 |
| ✅ | `acmt.024.001.04` **latest** | Identification Verification Report | 956 | 2 | 3 | 0 |
| ✅ | `acmt.027.001.01` | Account Switch Information Request | 1,819 | 2 | 1 | 0 |
| ✅ | `acmt.027.001.02` | Account Switch Information Request | 3,055 | 2 | 1 | 0 |
| ✅ | `acmt.027.001.03` | Account Switch Information Request | 3,055 | 2 | 1 | 0 |
| ✅ | `acmt.027.001.04` | Account Switch Information Request | 3,055 | 6 | 5 | 0 |
| ✅ | `acmt.027.001.05` | Account Switch Information Request | 3,201 | 12 | 13 | 0 |
| ✅ | `acmt.027.001.06` **latest** | Account Switch Information Request | 3,221 | 14 | 13 | 0 |
| ✅ | `acmt.028.001.01` | Account Switch Information Response | 1,206 | 15 | 8 | 0 |
| ✅ | `acmt.028.001.02` | Account Switch Information Response | 1,956 | 15 | 8 | 0 |
| ✅ | `acmt.028.001.03` | Account Switch Information Response | 1,956 | 15 | 8 | 0 |
| ✅ | `acmt.028.001.04` | Account Switch Information Response | 1,956 | 21 | 14 | 0 |
| ✅ | `acmt.028.001.05` | Account Switch Information Response | 2,040 | 21 | 16 | 0 |
| ✅ | `acmt.028.001.06` **latest** | Account Switch Information Response | 2,050 | 22 | 16 | 0 |
| ✅ | `acmt.029.001.01` | Account Switch Cancel Existing Payment | 1,099 | 15 | 8 | 0 |
| ✅ | `acmt.029.001.02` | Account Switch Cancel Existing Payment | 1,793 | 15 | 8 | 0 |
| ✅ | `acmt.029.001.03` | Account Switch Cancel Existing Payment | 1,793 | 15 | 8 | 0 |
| ✅ | `acmt.029.001.04` | Account Switch Cancel Existing Payment | 1,793 | 20 | 13 | 0 |
| ✅ | `acmt.029.001.05` | Account Switch Cancel Existing Payment | 1,868 | 20 | 15 | 0 |
| ✅ | `acmt.029.001.06` **latest** | Account Switch Cancel Existing Payment | 1,878 | 21 | 15 | 0 |
| ✅ | `acmt.030.001.01` | Account Switch Request Redirection | 236 | 0 | 1 | 0 |
| ✅ | `acmt.030.001.02` | Account Switch Request Redirection | 348 | 0 | 1 | 0 |
| ✅ | `acmt.030.001.03` | Account Switch Request Redirection | 348 | 2 | 3 | 0 |
| ✅ | `acmt.030.001.04` **latest** | Account Switch Request Redirection | 366 | 2 | 3 | 0 |
| ✅ | `acmt.031.001.01` | Account Switch Request Balance Transfer | 1,501 | 2 | 1 | 0 |
| ✅ | `acmt.031.001.02` | Account Switch Request Balance Transfer | 2,609 | 2 | 1 | 0 |
| ✅ | `acmt.031.001.03` | Account Switch Request Balance Transfer | 2,609 | 2 | 1 | 0 |
| ✅ | `acmt.031.001.04` | Account Switch Request Balance Transfer | 2,609 | 6 | 5 | 0 |
| ✅ | `acmt.031.001.05` | Account Switch Request Balance Transfer | 2,727 | 12 | 13 | 0 |
| ✅ | `acmt.031.001.06` **latest** | Account Switch Request Balance Transfer | 2,747 | 14 | 13 | 0 |
| ✅ | `acmt.032.001.01` | Account Switch Balance Transfer Acknowledgement | 1,400 | 2 | 1 | 0 |
| ✅ | `acmt.032.001.02` | Account Switch Balance Transfer Acknowledgement | 2,452 | 2 | 1 | 0 |
| ✅ | `acmt.032.001.03` | Account Switch Balance Transfer Acknowledgement | 2,452 | 2 | 1 | 0 |
| ✅ | `acmt.032.001.04` | Account Switch Balance Transfer Acknowledgement | 2,452 | 5 | 4 | 0 |
| ✅ | `acmt.032.001.05` | Account Switch Balance Transfer Acknowledgement | 2,561 | 11 | 12 | 0 |
| ✅ | `acmt.032.001.06` **latest** | Account Switch Balance Transfer Acknowledgement | 2,581 | 13 | 12 | 0 |
| ✅ | `acmt.033.001.01` | Account Switch Notify Account Switch Complete | 22 | 0 | 1 | 0 |
| ✅ | `acmt.033.001.02` **latest** | Account Switch Notify Account Switch Complete | 22 | 0 | 1 | 0 |
| ✅ | `acmt.034.001.01` | Account Switch Request Payment | 766 | 4 | 3 | 0 |
| ✅ | `acmt.034.001.02` | Account Switch Request Payment | 1,320 | 4 | 3 | 0 |
| ✅ | `acmt.034.001.03` | Account Switch Request Payment | 1,320 | 4 | 3 | 0 |
| ✅ | `acmt.034.001.04` | Account Switch Request Payment | 1,320 | 6 | 5 | 0 |
| ✅ | `acmt.034.001.05` | Account Switch Request Payment | 1,372 | 6 | 7 | 0 |
| ✅ | `acmt.034.001.06` **latest** | Account Switch Request Payment | 1,382 | 7 | 7 | 0 |
| ✅ | `acmt.035.001.01` | Account Switch Payment Response | 22 | 0 | 1 | 0 |
| ✅ | `acmt.035.001.02` **latest** | Account Switch Payment Response | 22 | 0 | 1 | 0 |
| ✅ | `acmt.036.001.01` **latest** | Account Switch Termination Switch | 22 | 0 | 1 | 0 |
| ✅ | `acmt.037.001.01` | Account Switch Technical Rejection | 22 | 0 | 1 | 0 |
| ✅ | `acmt.037.001.02` **latest** | Account Switch Technical Rejection | 22 | 0 | 1 | 0 |

[All areas](../MessageCoverage.md)
