# cain: Acquirer to Issuer Card Messages

76 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Not enforced* are the rules of the specification that cannot be checked on the message, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Not enforced |
|:-:|---|---|--:|--:|--:|
| ✅ | `cain.001.001.01` | Acquirer Authorisation Initiation | 709 | 0 | 48 |
| ✅ | `cain.001.001.02` | Authorisation Initiation | 2,075 | 0 | 73 |
| ✅ | `cain.001.001.04` | Authorisation Initiation | 2,422 | 0 | 42 |
| ✅ | `cain.001.001.05` **latest** | Authorisation Initiation | 2,466 | 0 | 28 |
| ✅ | `cain.002.001.01` | Acquirer Authorisation Response | 293 | 0 | 25 |
| ✅ | `cain.002.001.02` | Authorisation Response | 483 | 0 | 17 |
| ✅ | `cain.002.001.04` | Authorisation Response | 735 | 0 | 15 |
| ✅ | `cain.002.001.05` **latest** | Authorisation Response | 1,183 | 0 | 5 |
| ✅ | `cain.003.001.01` | Acquirer Financial Initiation | 729 | 0 | 49 |
| ✅ | `cain.003.001.02` | Financial Initiation | 2,075 | 0 | 73 |
| ✅ | `cain.003.001.04` | Financial Initiation | 3,292 | 0 | 52 |
| ✅ | `cain.003.001.05` **latest** | Financial Initiation | 3,473 | 0 | 33 |
| ✅ | `cain.004.001.01` | Acquirer Financial Response | 311 | 0 | 26 |
| ✅ | `cain.004.001.02` | Financial Response | 484 | 0 | 17 |
| ✅ | `cain.004.001.04` | Financial Response | 754 | 0 | 15 |
| ✅ | `cain.004.001.05` **latest** | Financial Response | 1,201 | 0 | 5 |
| ✅ | `cain.005.001.01` | Acquirer Reversal Initiation | 263 | 0 | 21 |
| ✅ | `cain.005.001.02` | Reversal Initiation | 568 | 0 | 18 |
| ✅ | `cain.005.001.04` | Reversal Initiation | 885 | 0 | 13 |
| ✅ | `cain.005.001.05` **latest** | Reversal Initiation | 1,233 | 0 | 5 |
| ✅ | `cain.006.001.01` | Acquirer Reversal Response | 219 | 0 | 21 |
| ✅ | `cain.006.001.02` | Reversal Response | 393 | 0 | 14 |
| ✅ | `cain.006.001.04` | Reversal Response | 513 | 0 | 12 |
| ✅ | `cain.006.001.05` **latest** | Reversal Response | 1,044 | 0 | 3 |
| ✅ | `cain.007.001.01` **latest** | Reconciliation Initiation | 170 | 0 | 10 |
| ✅ | `cain.008.001.01` **latest** | Reconciliation Response | 170 | 0 | 10 |
| ✅ | `cain.009.001.01` **latest** | Network Management Initiation | 116 | 0 | 11 |
| ✅ | `cain.010.001.01` **latest** | Network Management Response | 117 | 0 | 11 |
| ✅ | `cain.011.001.01` **latest** | Key Exchange Initiation | 289 | 0 | 34 |
| ✅ | `cain.012.001.01` **latest** | Key Exchange Response | 290 | 0 | 34 |
| ✅ | `cain.013.001.01` **latest** | Acquirer Rejection | 40 | 0 | 3 |
| ✅ | `cain.014.001.01` | Retrieval Fulfilment Initiation | 1,115 | 0 | 53 |
| ✅ | `cain.014.001.03` | Retrieval Fulfilment Initiation | 1,545 | 0 | 19 |
| ✅ | `cain.014.001.04` **latest** | Retrieval Fulfilment Initiation | 1,835 | 0 | 6 |
| ✅ | `cain.015.001.01` | Retrieval Fulfilment Response | 441 | 0 | 12 |
| ✅ | `cain.015.001.03` | Retrieval Fulfilment Response | 703 | 0 | 10 |
| ✅ | `cain.015.001.04` **latest** | Retrieval Fulfilment Response | 852 | 0 | 1 |
| ✅ | `cain.016.001.01` | Inquiry Initiation | 738 | 0 | 44 |
| ✅ | `cain.016.001.03` | Inquiry Initiation | 846 | 0 | 18 |
| ✅ | `cain.016.001.04` **latest** | Inquiry Verification Initiation | 1,196 | 0 | 7 |
| ✅ | `cain.017.001.01` | Inquiry Response | 439 | 0 | 13 |
| ✅ | `cain.017.001.03` | Inquiry Response | 670 | 0 | 14 |
| ✅ | `cain.017.001.04` **latest** | Inquiry Verification Response | 1,081 | 0 | 4 |
| ✅ | `cain.018.001.01` | Verification Initiation | 818 | 0 | 46 |
| ✅ | `cain.018.001.02` | Verification Initiation | 1,259 | 0 | 46 |
| ✅ | `cain.018.001.03` **latest** | Verification Initiation | 1,069 | 0 | 18 |
| ✅ | `cain.019.001.01` | Verification Response | 384 | 0 | 13 |
| ✅ | `cain.019.001.02` | Verification Response | 660 | 0 | 15 |
| ✅ | `cain.019.001.03` **latest** | Verification Response | 670 | 0 | 14 |
| ✅ | `cain.020.001.01` | Amendment | 211 | 0 | 9 |
| ✅ | `cain.020.001.03` | Amendment | 255 | 0 | 8 |
| ✅ | `cain.020.001.04` **latest** | Amendment | 243 | 0 | 0 |
| ✅ | `cain.021.001.01` | Retrieval Initiation | 1,122 | 0 | 53 |
| ✅ | `cain.021.001.03` | Retrieval Initiation | 1,559 | 0 | 19 |
| ✅ | `cain.021.001.04` **latest** | Retrieval Initiation | 1,869 | 0 | 6 |
| ✅ | `cain.022.001.01` | Retrieval Response | 440 | 0 | 12 |
| ✅ | `cain.022.001.03` | Retrieval Response | 702 | 0 | 10 |
| ✅ | `cain.022.001.04` **latest** | Retrieval Response | 851 | 0 | 1 |
| ✅ | `cain.023.001.01` | Card Management Initiation | 776 | 0 | 44 |
| ✅ | `cain.023.001.03` | Card Management Initiation | 849 | 0 | 18 |
| ✅ | `cain.023.001.04` **latest** | Card Management Initiation | 977 | 0 | 7 |
| ✅ | `cain.024.001.01` | Card Management Response | 452 | 0 | 14 |
| ✅ | `cain.024.001.03` | Card Management Response | 655 | 0 | 13 |
| ✅ | `cain.024.001.04` **latest** | Card Management Response | 855 | 0 | 4 |
| ✅ | `cain.025.001.01` | Addendum Initiation | 1,385 | 0 | 34 |
| ✅ | `cain.025.001.03` | Addendum Initiation | 1,732 | 0 | 31 |
| ✅ | `cain.025.001.04` **latest** | Addendum Initiation | 1,632 | 0 | 19 |
| ✅ | `cain.026.001.01` | Addendum Response | 258 | 0 | 10 |
| ✅ | `cain.026.001.03` | Addendum Response | 386 | 0 | 11 |
| ✅ | `cain.026.001.04` **latest** | Addendum Response | 466 | 0 | 0 |
| ✅ | `cain.027.001.01` | Charge Back Initiation | 1,163 | 0 | 54 |
| ✅ | `cain.027.001.03` | Charge Back Initiation | 1,544 | 0 | 19 |
| ✅ | `cain.027.001.04` **latest** | Charge Back Initiation | 1,897 | 0 | 6 |
| ✅ | `cain.028.001.01` | Charge Back Response | 337 | 0 | 11 |
| ✅ | `cain.028.001.03` | Charge Back Response | 432 | 0 | 10 |
| ✅ | `cain.028.001.04` **latest** | Charge Back Response | 801 | 0 | 1 |

[All areas](../MessageCoverage.md)
