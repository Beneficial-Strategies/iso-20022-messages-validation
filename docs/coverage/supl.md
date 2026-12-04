# supl

78 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `supl.001.001.10` | DTCCCANOCSD Data SD1 | 511 | 8 | 6 | 34 |
| ✅ | `supl.001.001.11` | DTCCCANOCSD Data SD1 | 520 | 8 | 6 | 34 |
| ✅ | `supl.001.001.12` | DTCCCANOCSD Data SD1 | 520 | 8 | 6 | 34 |
| ✅ | `supl.001.001.13` | DTCCCANOCSD Data SD1 | 539 | 8 | 6 | 34 |
| ✅ | `supl.001.001.14` | DTCCCANOCSD Data SD1 | 534 | 8 | 6 | 34 |
| ✅ | `supl.001.001.15` | DTCCCANOCSD Data SD1 | 535 | 8 | 6 | 34 |
| ✅ | `supl.001.001.16` | DTCCCANOCSD Data SD1 | 538 | 8 | 6 | 34 |
| ✅ | `supl.001.001.17` | DTCCCANOCSD Data SD1 | 539 | 8 | 6 | 34 |
| ✅ | `supl.001.001.18` **latest** | DTCCCANOCSD Data SD1 | 549 | 8 | 6 | 35 |
| ✅ | `supl.002.001.06` **latest** | DTCCCANO Market Data SD1 | 419 | 12 | 7 | 26 |
| ✅ | `supl.003.001.03` **latest** | DTCCCANO Service Data SD1 | 113 | 8 | 2 | 10 |
| ✅ | `supl.004.001.03` **latest** | DTCCCANO Custodian SD1 | 40 | 0 | 0 | 2 |
| ✅ | `supl.005.001.03` **latest** | DTCCCANO Derivative SD1 | 18 | 0 | 0 | 1 |
| ✅ | `supl.006.001.07` | DTCCCACNSD1 | 30 | 4 | 1 | 2 |
| ✅ | `supl.006.001.08` | DTCCCACNSD1 | 34 | 4 | 1 | 2 |
| ✅ | `supl.006.001.09` | DTCCCACNSD1 | 35 | 4 | 1 | 2 |
| ✅ | `supl.006.001.10` | DTCCCACNSD1 | 37 | 4 | 1 | 2 |
| ✅ | `supl.006.001.11` | DTCCCACNSD1 | 37 | 4 | 1 | 2 |
| ✅ | `supl.006.001.12` **latest** | DTCCCACNSD1 | 37 | 4 | 1 | 2 |
| ✅ | `supl.007.001.07` | DTCCCANO Eligible Balance SD1 | 119 | 0 | 0 | 12 |
| ✅ | `supl.007.001.08` | DTCCCANO Eligible Balance SD1 | 119 | 0 | 0 | 12 |
| ✅ | `supl.007.001.09` | DTCCCANO Eligible Balance SD1 | 119 | 0 | 0 | 12 |
| ✅ | `supl.007.001.10` | DTCCCANO Eligible Balance SD1 | 120 | 0 | 0 | 12 |
| ✅ | `supl.007.001.11` | DTCCCANO Eligible Balance SD1 | 120 | 0 | 0 | 12 |
| ✅ | `supl.007.001.12` **latest** | DTCCCANO Eligible Balance SD1 | 120 | 0 | 0 | 12 |
| ✅ | `supl.008.001.04` | DTCCCAINSD1 | 98 | 0 | 0 | 0 |
| ✅ | `supl.008.001.05` | DTCCCAINSD1 | 103 | 0 | 0 | 0 |
| ✅ | `supl.008.001.06` | DTCCCAINSD1 | 102 | 0 | 0 | 0 |
| ✅ | `supl.008.001.07` **latest** | DTCCCAINSD1 | 109 | 0 | 0 | 0 |
| ✅ | `supl.009.001.06` | DTCCCAPASD1 | 408 | 4 | 1 | 40 |
| ✅ | `supl.009.001.07` | DTCCCAPASD1 | 158 | 0 | 0 | 13 |
| ✅ | `supl.009.001.08` | DTCCCAPASD1 | 158 | 0 | 0 | 13 |
| ✅ | `supl.009.001.09` | DTCCCAPASD1 | 159 | 0 | 0 | 13 |
| ✅ | `supl.009.001.10` | DTCCCAPASD1 | 159 | 0 | 0 | 13 |
| ✅ | `supl.009.001.11` **latest** | DTCCCAPASD1 | 159 | 0 | 0 | 13 |
| ✅ | `supl.010.001.06` | DTCCCAPSSD1 | 257 | 4 | 1 | 27 |
| ✅ | `supl.010.001.07` | DTCCCAPSSD1 | 260 | 4 | 1 | 27 |
| ✅ | `supl.010.001.08` | DTCCCAPSSD1 | 266 | 4 | 1 | 27 |
| ✅ | `supl.010.001.09` | DTCCCAPSSD1 | 266 | 4 | 1 | 27 |
| ✅ | `supl.010.001.10` **latest** | DTCCCAPSSD1 | 266 | 4 | 1 | 27 |
| ✅ | `supl.011.001.06` | DTCCCACOSD1 | 208 | 0 | 0 | 14 |
| ✅ | `supl.011.001.07` | DTCCCACOSD1 | 184 | 0 | 0 | 12 |
| ✅ | `supl.011.001.08` | DTCCCACOSD1 | 188 | 0 | 0 | 12 |
| ✅ | `supl.011.001.09` | DTCCCACOSD1 | 189 | 0 | 0 | 12 |
| ✅ | `supl.011.001.10` | DTCCCACOSD1 | 189 | 0 | 0 | 12 |
| ✅ | `supl.011.001.11` **latest** | DTCCCACOSD1 | 189 | 0 | 0 | 12 |
| ✅ | `supl.017.001.01` **latest** | Payment SD1 | 79 | 0 | 0 | 7 |
| ✅ | `supl.025.001.01` | DTCCCARESD1 | 3 | 0 | 0 | 0 |
| ✅ | `supl.025.001.02` | DTCCCARESD1 | 4 | 0 | 0 | 0 |
| ✅ | `supl.025.001.03` | DTCCCARESD1 | 6 | 0 | 0 | 0 |
| ✅ | `supl.025.001.04` | DTCCCARESD1 | 5 | 0 | 0 | 0 |
| ✅ | `supl.025.001.05` **latest** | DTCCCARESD1 | 5 | 0 | 0 | 0 |
| ✅ | `supl.027.001.01` **latest** | Information Response SD1 | 142 | 0 | 0 | 6 |
| ✅ | `supl.030.001.02` | DTCCCAISSD1 | 64 | 0 | 0 | 0 |
| ✅ | `supl.030.001.03` | DTCCCAISSD1 | 50 | 0 | 0 | 0 |
| ✅ | `supl.030.001.04` | DTCCCAISSD1 | 67 | 0 | 0 | 3 |
| ✅ | `supl.030.001.05` | DTCCCAISSD1 | 69 | 0 | 0 | 3 |
| ✅ | `supl.030.001.06` | DTCCCAISSD1 | 75 | 0 | 0 | 3 |
| ✅ | `supl.030.001.07` | DTCCCAISSD1 | 86 | 0 | 0 | 3 |
| ✅ | `supl.030.001.08` **latest** | DTCCCAISSD1 | 91 | 0 | 0 | 3 |
| ✅ | `supl.031.001.02` | DTCCCASTSD1 | 160 | 0 | 0 | 16 |
| ✅ | `supl.031.001.03` | DTCCCASTSD1 | 88 | 0 | 0 | 9 |
| ✅ | `supl.031.001.04` | DTCCCASTSD1 | 89 | 0 | 0 | 9 |
| ✅ | `supl.031.001.05` | DTCCCASTSD1 | 90 | 0 | 0 | 9 |
| ✅ | `supl.031.001.06` **latest** | DTCCCASTSD1 | 101 | 0 | 0 | 9 |
| ✅ | `supl.032.001.01` | DTCCCAICSD1 | 22 | 0 | 0 | 0 |
| ✅ | `supl.032.001.02` **latest** | DTCCCAICSD1 | 11 | 0 | 0 | 0 |
| ✅ | `supl.033.001.01` | DTCCCACSSD1 | 38 | 0 | 0 | 0 |
| ✅ | `supl.033.001.02` | DTCCCACSSD1 | 25 | 0 | 1 | 0 |
| ✅ | `supl.033.001.03` **latest** | DTCCCACSSD1 | 25 | 0 | 1 | 0 |
| ✅ | `supl.034.001.01` | DTCCCAPCSD1 | 4 | 0 | 0 | 0 |
| ✅ | `supl.034.001.02` | DTCCCAPCSD1 | 4 | 0 | 0 | 0 |
| ✅ | `supl.034.001.03` | DTCCCAPCSD1 | 6 | 0 | 0 | 0 |
| ✅ | `supl.034.001.04` | DTCCCAPCSD1 | 6 | 0 | 0 | 0 |
| ✅ | `supl.034.001.05` **latest** | DTCCCAPCSD1 | 6 | 0 | 0 | 0 |
| ✅ | `supl.035.001.01` **latest** | EUPSD2 SCA Data SD1 | 8 | 0 | 0 | 2 |
| ✅ | `supl.043.001.01` **latest** | Multiple Foreign Exchange SD1 | 14 | 0 | 0 | 1 |
| ✅ | `supl.044.001.01` **latest** | Multiple Debit Accounts SD1 | 37 | 0 | 0 | 4 |

[All areas](../MessageCoverage.md)
