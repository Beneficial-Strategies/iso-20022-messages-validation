# auth: Authorities

177 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `auth.001.001.01` | Information Request Opening | 213 | 0 | 1 | 0 |
| ✅ | `auth.001.001.02` **latest** | Information Request Opening | 312 | 1 | 2 | 0 |
| ✅ | `auth.002.001.01` | Information Request Response | 218 | 0 | 1 | 0 |
| ✅ | `auth.002.001.02` **latest** | Information Request Response | 317 | 1 | 2 | 0 |
| ✅ | `auth.003.001.01` **latest** | Information Request Status Change Notification | 7 | 0 | 1 | 0 |
| ✅ | `auth.008.001.02` **latest** | Regulatory Transaction Report | 196 | 4 | 2 | 0 |
| ✅ | `auth.009.001.02` **latest** | Regulatory Transaction Report Cancellation Request | 198 | 4 | 1 | 0 |
| ✅ | `auth.010.001.01` **latest** | Regulatory Transaction Report Status | 46 | 0 | 0 | 0 |
| ✅ | `auth.011.001.01` **latest** | Regulatory Transaction Report Cancellation Status | 46 | 0 | 0 | 0 |
| ✅ | `auth.012.001.01` | Money Market Secured Market Statistical Report | 84 | 1 | 2 | 0 |
| ✅ | `auth.012.001.02` **latest** | Money Market Secured Market Statistical Report | 83 | 0 | 2 | 0 |
| ✅ | `auth.013.001.01` | Money Market Unsecured Market Statistical Report | 74 | 1 | 2 | 0 |
| ✅ | `auth.013.001.02` **latest** | Money Market Unsecured Market Statistical Report | 73 | 0 | 2 | 0 |
| ✅ | `auth.014.001.01` | Money Market Foreign Exchange Swaps Statistical Report | 58 | 0 | 2 | 0 |
| ✅ | `auth.014.001.02` **latest** | Money Market Foreign Exchange Swaps Statistical Report | 60 | 0 | 2 | 0 |
| ✅ | `auth.015.001.01` | Money Market Overnight Index Swaps Statistical Report | 56 | 1 | 2 | 0 |
| ✅ | `auth.015.001.02` **latest** | Money Market Overnight Index Swaps Statistical Report | 55 | 0 | 2 | 0 |
| ✅ | `auth.016.001.01` | Financial Instrument Reporting Transaction Report | 352 | 0 | 3 | 0 |
| ✅ | `auth.016.001.02` | Financial Instrument Reporting Transaction Report | 352 | 0 | 3 | 0 |
| ✅ | `auth.016.001.03` **latest** | Financial Instrument Reporting Transaction Report | 390 | 0 | 3 | 0 |
| ✅ | `auth.017.001.01` | Financial Instrument Reporting Reference Data Report | 381 | 4 | 8 | 0 |
| ✅ | `auth.017.001.02` **latest** | Financial Instrument Reporting Reference Data Report | 382 | 4 | 8 | 0 |
| ✅ | `auth.018.001.01` | Contract Registration Request | 780 | 1 | 3 | 0 |
| ✅ | `auth.018.001.02` | Contract Registration Request | 988 | 1 | 3 | 0 |
| ✅ | `auth.018.001.03` | Contract Registration Request | 974 | 3 | 3 | 0 |
| ✅ | `auth.018.001.04` **latest** | Contract Registration Request | 1,030 | 3 | 3 | 0 |
| ✅ | `auth.019.001.01` | Contract Registration Confirmation | 886 | 1 | 2 | 0 |
| ✅ | `auth.019.001.02` | Contract Registration Confirmation | 1,150 | 1 | 2 | 0 |
| ✅ | `auth.019.001.03` | Contract Registration Confirmation | 1,135 | 3 | 2 | 0 |
| ✅ | `auth.019.001.04` **latest** | Contract Registration Confirmation | 1,199 | 3 | 2 | 0 |
| ✅ | `auth.020.001.01` | Contract Registration Closure Request | 223 | 0 | 2 | 0 |
| ✅ | `auth.020.001.02` | Contract Registration Closure Request | 317 | 0 | 2 | 0 |
| ✅ | `auth.020.001.03` | Contract Registration Closure Request | 413 | 0 | 2 | 0 |
| ✅ | `auth.020.001.04` **latest** | Contract Registration Closure Request | 436 | 0 | 2 | 0 |
| ✅ | `auth.021.001.01` | Contract Registration Amendment Request | 779 | 1 | 3 | 0 |
| ✅ | `auth.021.001.02` | Contract Registration Amendment Request | 987 | 1 | 3 | 0 |
| ✅ | `auth.021.001.03` | Contract Registration Amendment Request | 973 | 3 | 3 | 0 |
| ✅ | `auth.021.001.04` **latest** | Contract Registration Amendment Request | 1,029 | 3 | 3 | 0 |
| ✅ | `auth.022.001.01` | Contract Registration Statement | 1,288 | 2 | 5 | 0 |
| ✅ | `auth.022.001.02` | Contract Registration Statement | 1,653 | 2 | 5 | 0 |
| ✅ | `auth.022.001.03` | Contract Registration Statement | 1,657 | 5 | 6 | 0 |
| ✅ | `auth.022.001.04` **latest** | Contract Registration Statement | 1,739 | 5 | 6 | 0 |
| ✅ | `auth.023.001.01` | Contract Registration Statement Request | 227 | 0 | 2 | 0 |
| ✅ | `auth.023.001.02` | Contract Registration Statement Request | 321 | 0 | 2 | 0 |
| ✅ | `auth.023.001.03` | Contract Registration Statement Request | 321 | 0 | 2 | 0 |
| ✅ | `auth.023.001.04` **latest** | Contract Registration Statement Request | 339 | 0 | 2 | 0 |
| ✅ | `auth.024.001.01` | Payment Regulatory Information Notification | 321 | 1 | 2 | 0 |
| ✅ | `auth.024.001.02` | Payment Regulatory Information Notification | 450 | 1 | 2 | 0 |
| ✅ | `auth.024.001.03` | Payment Regulatory Information Notification | 449 | 2 | 3 | 0 |
| ✅ | `auth.024.001.04` **latest** | Payment Regulatory Information Notification | 473 | 2 | 3 | 0 |
| ✅ | `auth.025.001.01` | Currency Control Supporting Document Delivery | 291 | 0 | 2 | 0 |
| ✅ | `auth.025.001.02` | Currency Control Supporting Document Delivery | 413 | 0 | 2 | 0 |
| ✅ | `auth.025.001.03` | Currency Control Supporting Document Delivery | 423 | 0 | 2 | 0 |
| ✅ | `auth.025.001.04` **latest** | Currency Control Supporting Document Delivery | 447 | 0 | 2 | 0 |
| ✅ | `auth.026.001.01` | Currency Control Request Or Letter | 449 | 0 | 2 | 0 |
| ✅ | `auth.026.001.02` | Currency Control Request Or Letter | 665 | 0 | 2 | 0 |
| ✅ | `auth.026.001.03` | Currency Control Request Or Letter | 670 | 0 | 2 | 0 |
| ✅ | `auth.026.001.04` **latest** | Currency Control Request Or Letter | 718 | 0 | 2 | 0 |
| ✅ | `auth.027.001.01` | Currency Control Status Advice | 517 | 3 | 1 | 0 |
| ✅ | `auth.027.001.02` | Currency Control Status Advice | 715 | 3 | 1 | 0 |
| ✅ | `auth.027.001.03` | Currency Control Status Advice | 715 | 3 | 1 | 0 |
| ✅ | `auth.027.001.04` **latest** | Currency Control Status Advice | 759 | 3 | 1 | 0 |
| ✅ | `auth.028.001.01` **latest** | Money Market Statistical Report Status Advice | 40 | 0 | 2 | 0 |
| ✅ | `auth.029.001.01` | Derivatives Trade Report Query | 132 | 9 | 2 | 0 |
| ✅ | `auth.029.001.02` | Derivatives Trade Report Query | 132 | 12 | 2 | 0 |
| ✅ | `auth.029.001.03` | Derivatives Trade Report Query | 169 | 14 | 5 | 0 |
| ✅ | `auth.029.001.04` | Derivatives Trade Report Query | 309 | 7 | 5 | 0 |
| ✅ | `auth.029.001.05` **latest** | Derivatives Trade Report Query | 309 | 7 | 5 | 0 |
| ✅ | `auth.030.001.01` | Derivatives Trade Report | 5,886 | 136 | 18 | 0 |
| ✅ | `auth.030.001.02` | Derivatives Trade Report | 6,619 | 130 | 11 | 0 |
| ✅ | `auth.030.001.03` | Derivatives Trade Report | 12,879 | 253 | 68 | 0 |
| ✅ | `auth.030.001.04` **latest** | Derivatives Trade Report | 13,726 | 286 | 90 | 0 |
| ✅ | `auth.031.001.01` **latest** | Financial Instrument Reporting Status Advice | 43 | 0 | 3 | 0 |
| ✅ | `auth.032.001.01` **latest** | Financial Instrument Reporting Equity Transparency Data Report | 42 | 0 | 3 | 0 |
| ✅ | `auth.033.001.01` | Financial Instrument Reporting Non Equity Transparency Data Report | 146 | 0 | 3 | 0 |
| ✅ | `auth.033.001.02` | Financial Instrument Reporting Non Equity Transparency Data Report | 148 | 0 | 3 | 0 |
| ✅ | `auth.033.001.03` **latest** | Financial Instrument Reporting Non Equity Transparency Data Report | 148 | 0 | 3 | 0 |
| ✅ | `auth.034.001.01` **latest** | Invoice Tax Report | 351 | 0 | 2 | 0 |
| ✅ | `auth.035.001.01` **latest** | Financial Instrument Reporting Trading Volume Cap Data Report | 52 | 0 | 3 | 0 |
| ✅ | `auth.036.001.01` | Financial Instrument Reporting Reference Data Delta Report | 1,084 | 12 | 16 | 0 |
| ✅ | `auth.036.001.02` | Financial Instrument Reporting Reference Data Delta Report | 1,087 | 12 | 16 | 0 |
| ✅ | `auth.036.001.03` **latest** | Financial Instrument Reporting Reference Data Delta Report | 1,434 | 16 | 21 | 0 |
| ✅ | `auth.038.001.01` **latest** | Invoice Tax Report Status Advice | 61 | 0 | 2 | 0 |
| ✅ | `auth.039.001.01` **latest** | Financial Instrument Reporting Non Working Day Report | 43 | 0 | 1 | 0 |
| ✅ | `auth.040.001.01` **latest** | Financial Instrument Reporting Equity Trading Activity Report | 53 | 0 | 3 | 0 |
| ✅ | `auth.041.001.01` **latest** | Financial Instrument Reporting Non Equity Trading Activity Report | 45 | 0 | 3 | 0 |
| ✅ | `auth.042.001.01` | Financial Instrument Reporting Invalid Reference Data Report | 374 | 4 | 9 | 0 |
| ✅ | `auth.042.001.02` **latest** | Financial Instrument Reporting Invalid Reference Data Report | 375 | 4 | 9 | 0 |
| ✅ | `auth.043.001.01` **latest** | Financial Instrument Reporting Reference Data Index Report | 47 | 0 | 1 | 0 |
| ✅ | `auth.044.001.01` | Financial Instrument Reporting Equity Trading Activity Result | 59 | 0 | 4 | 0 |
| ✅ | `auth.044.001.02` | Financial Instrument Reporting Equity Trading Activity Result | 60 | 0 | 4 | 0 |
| ✅ | `auth.044.001.03` **latest** | Financial Instrument Reporting Equity Trading Activity Result | 71 | 0 | 4 | 0 |
| ✅ | `auth.045.001.01` | Financial Instrument Reporting Non Equity Trading Activity Result | 77 | 0 | 3 | 0 |
| ✅ | `auth.045.001.02` | Financial Instrument Reporting Non Equity Trading Activity Result | 78 | 0 | 3 | 0 |
| ✅ | `auth.045.001.03` **latest** | Financial Instrument Reporting Non Equity Trading Activity Result | 95 | 0 | 3 | 0 |
| ✅ | `auth.047.001.01` **latest** | Financial Instrument Reporting Country Code Report | 25 | 0 | 1 | 0 |
| ✅ | `auth.048.001.01` **latest** | Financial Instrument Reporting Currency Code Report | 31 | 0 | 1 | 0 |
| ✅ | `auth.049.001.01` | Financial Instrument Reporting Market Identification Code Report | 39 | 0 | 1 | 0 |
| ✅ | `auth.049.001.02` **latest** | Financial Instrument Reporting Market Identification Code Report | 39 | 0 | 1 | 0 |
| ✅ | `auth.050.001.01` **latest** | Financial Instrument Reporting Instrument Classification Report | 20 | 0 | 1 | 0 |
| ✅ | `auth.052.001.01` | Securities Financing Reporting Transaction Report | 7,105 | 0 | 9 | 0 |
| ✅ | `auth.052.001.02` **latest** | Securities Financing Reporting Transaction Report | 8,628 | 67 | 9 | 0 |
| ✅ | `auth.053.001.01` **latest** | Financial Instrument Reporting Trading Volume Cap Result Report | 54 | 0 | 1 | 0 |
| ✅ | `auth.054.001.01` **latest** | CCP Clearing Member Report | 71 | 0 | 1 | 0 |
| ✅ | `auth.055.001.01` **latest** | CCP Member Requirements Report | 79 | 0 | 1 | 0 |
| ✅ | `auth.056.001.01` **latest** | CCP Member Obligations Report | 46 | 0 | 1 | 0 |
| ✅ | `auth.057.001.01` | CCP Portfolio Stress Testing Definition Report | 61 | 0 | 1 | 0 |
| ✅ | `auth.057.001.02` **latest** | CCP Portfolio Stress Testing Definition Report | 60 | 0 | 1 | 0 |
| ✅ | `auth.058.001.01` **latest** | CCP Portfolio Stress Testing Result Report | 32 | 0 | 1 | 0 |
| ✅ | `auth.059.001.01` | CCP Income Statement And Capital Adequacy Report | 72 | 0 | 1 | 0 |
| ✅ | `auth.059.001.02` **latest** | CCP Income Statement And Capital Adequacy Report | 82 | 0 | 1 | 0 |
| ✅ | `auth.060.001.01` | CCP Daily Cash Flows Report | 60 | 0 | 1 | 0 |
| ✅ | `auth.060.001.02` **latest** | CCP Daily Cash Flows Report | 64 | 0 | 1 | 0 |
| ✅ | `auth.061.001.01` | CCP Investments Report | 50 | 0 | 1 | 0 |
| ✅ | `auth.061.001.02` **latest** | CCP Investments Report | 63 | 1 | 1 | 0 |
| ✅ | `auth.062.001.01` **latest** | CCP Liquidity Stress Testing Definition Report | 15 | 0 | 1 | 0 |
| ✅ | `auth.063.001.01` **latest** | CCP Liquidity Stress Testing Result Report | 242 | 0 | 2 | 0 |
| ✅ | `auth.064.001.01` | CCP Available Financial Resources Report | 32 | 0 | 1 | 0 |
| ✅ | `auth.064.001.02` **latest** | CCP Available Financial Resources Report | 36 | 2 | 1 | 0 |
| ✅ | `auth.065.001.01` **latest** | CCP Back Testing Definition Report | 18 | 0 | 1 | 0 |
| ✅ | `auth.066.001.01` **latest** | CCP Back Testing Result Report | 21 | 0 | 1 | 0 |
| ✅ | `auth.067.001.01` **latest** | CCP Collateral Report | 58 | 0 | 1 | 0 |
| ✅ | `auth.068.001.01` **latest** | CCP Account Position Report | 43 | 1 | 1 | 0 |
| ✅ | `auth.069.001.01` | CCP Cleared Product Report | 114 | 0 | 1 | 0 |
| ✅ | `auth.069.001.02` | CCP Cleared Product Report | 117 | 0 | 1 | 0 |
| ✅ | `auth.069.001.03` **latest** | CCP Cleared Product Report | 125 | 0 | 1 | 0 |
| ✅ | `auth.070.001.01` | Securities Financing Reporting Transaction Margin Data Report | 206 | 0 | 5 | 0 |
| ✅ | `auth.070.001.02` **latest** | Securities Financing Reporting Transaction Margin Data Report | 328 | 6 | 5 | 0 |
| ✅ | `auth.071.001.01` | Securities Financing Reporting Transaction Reused Collateral Data Report | 210 | 0 | 5 | 0 |
| ✅ | `auth.071.001.02` **latest** | Securities Financing Reporting Transaction Reused Collateral Data Report | 279 | 3 | 5 | 0 |
| ✅ | `auth.072.001.01` **latest** | Settlement Internaliser Report | 1,048 | 0 | 1 | 0 |
| ✅ | `auth.076.001.01` **latest** | Financial Supervised Party Identity Report | 145 | 1 | 3 | 0 |
| ✅ | `auth.077.001.01` **latest** | Financial Benchmark Report | 249 | 17 | 8 | 0 |
| ✅ | `auth.078.001.01` | Securities Financing Reporting Pairing Request | 43 | 0 | 1 | 0 |
| ✅ | `auth.078.001.02` **latest** | Securities Financing Reporting Pairing Request | 72 | 0 | 1 | 0 |
| ✅ | `auth.079.001.01` | Securities Financing Reporting Transaction State Report | 1,611 | 0 | 2 | 0 |
| ✅ | `auth.079.001.02` **latest** | Securities Financing Reporting Transaction State Report | 1,861 | 16 | 2 | 0 |
| ✅ | `auth.080.001.01` | Securities Financing Reporting Reconciliation Status Advice | 1,444 | 0 | 2 | 0 |
| ✅ | `auth.080.001.02` **latest** | Securities Financing Reporting Reconciliation Status Advice | 1,762 | 112 | 2 | 0 |
| ✅ | `auth.083.001.01` | Securities Financing Reporting Missing Collateral Request | 29 | 0 | 1 | 0 |
| ✅ | `auth.083.001.02` **latest** | Securities Financing Reporting Missing Collateral Request | 48 | 0 | 1 | 0 |
| ✅ | `auth.084.001.01` | Securities Financing Reporting Transaction Status Advice | 125 | 0 | 2 | 0 |
| ✅ | `auth.084.001.02` **latest** | Securities Financing Reporting Transaction Status Advice | 223 | 0 | 2 | 0 |
| ✅ | `auth.085.001.01` | Securities Financing Reporting Margin Data Transaction State Report | 70 | 0 | 2 | 0 |
| ✅ | `auth.085.001.02` **latest** | Securities Financing Reporting Margin Data Transaction State Report | 102 | 3 | 2 | 0 |
| ✅ | `auth.086.001.01` | Securities Financing Reporting Reused Collateral Data Transaction State Report | 75 | 0 | 2 | 0 |
| ✅ | `auth.086.001.02` **latest** | Securities Financing Reporting Reused Collateral Data Transaction State Report | 93 | 2 | 2 | 0 |
| ✅ | `auth.090.001.01` | Derivatives Trade Position Set Report | 541 | 2 | 1 | 0 |
| ✅ | `auth.090.001.02` **latest** | Derivatives Trade Position Set Report | 1,900 | 60 | 9 | 0 |
| ✅ | `auth.091.001.01` | Derivatives Trade Reconciliation Statistical Report | 184 | 0 | 1 | 0 |
| ✅ | `auth.091.001.02` | Derivatives Trade Reconciliation Statistical Report | 1,812 | 130 | 4 | 0 |
| ✅ | `auth.091.001.03` **latest** | Derivatives Trade Reconciliation Statistical Report | 1,795 | 128 | 4 | 0 |
| ✅ | `auth.092.001.01` | Derivatives Trade Rejection Statistical Report | 60 | 0 | 1 | 0 |
| ✅ | `auth.092.001.02` | Derivatives Trade Rejection Statistical Report | 82 | 0 | 1 | 0 |
| ✅ | `auth.092.001.03` | Derivatives Trade Rejection Statistical Report | 222 | 2 | 2 | 0 |
| ✅ | `auth.092.001.04` **latest** | Derivatives Trade Rejection Statistical Report | 191 | 2 | 2 | 0 |
| ✅ | `auth.094.001.01` | Securities Financing Reporting Transaction Query | 133 | 12 | 2 | 0 |
| ✅ | `auth.094.001.02` **latest** | Securities Financing Reporting Transaction Query | 135 | 17 | 1 | 0 |
| ✅ | `auth.100.001.01` **latest** | Settlement Fails Monthly Report | 24,242 | 8 | 3 | 0 |
| ✅ | `auth.101.001.01` **latest** | Settlement Fails Annual Report | 78 | 1 | 1 | 0 |
| ✅ | `auth.102.001.01` **latest** | Financial Instrument Reporting Cancellation Report | 376 | 4 | 8 | 0 |
| ✅ | `auth.105.001.01` **latest** | Securities Financing Reporting Position Set Report | 742 | 34 | 4 | 0 |
| ✅ | `auth.106.001.01` **latest** | Derivatives Trade Warnings Report | 477 | 12 | 4 | 0 |
| ✅ | `auth.107.001.01` | Derivatives Trade State Report | 1,199 | 24 | 8 | 0 |
| ✅ | `auth.107.001.02` **latest** | Derivatives Trade State Report | 1,276 | 27 | 10 | 0 |
| ✅ | `auth.108.001.01` | Derivatives Trade Margin Data Report | 1,147 | 16 | 10 | 0 |
| ✅ | `auth.108.001.02` **latest** | Derivatives Trade Margin Data Report | 1,151 | 16 | 14 | 0 |
| ✅ | `auth.109.001.01` | Derivatives Trade Margin Data Transaction State Report | 310 | 4 | 4 | 0 |
| ✅ | `auth.109.001.02` **latest** | Derivatives Trade Margin Data Transaction State Report | 311 | 4 | 5 | 0 |
| ✅ | `auth.112.001.01` **latest** | CCP Interoperability Report | 84 | 0 | 1 | 0 |
| ✅ | `auth.113.001.01` **latest** | Order Book Report | 308 | 6 | 1 | 0 |
| ✅ | `auth.114.001.01` **latest** | Regulatory Metadata Report | 204 | 2 | 2 | 0 |
| ✅ | `auth.120.001.01` **latest** | Financial Instrument Status Report | 60 | 0 | 1 | 0 |
| ✅ | `auth.121.001.01` **latest** | Trading System Status Report | 54 | 0 | 1 | 0 |
| ✅ | `auth.122.001.01` **latest** | Pre Trade Input Market Data Report | 86 | 0 | 4 | 0 |
| ✅ | `auth.123.001.01` **latest** | Pre Trade Output Market Data Report | 84 | 0 | 1 | 0 |
| ✅ | `auth.124.001.01` **latest** | Post Trade Market Data Report | 107 | 0 | 1 | 0 |

[All areas](../MessageCoverage.md)
